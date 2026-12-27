using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Waher.Content.Markdown.Functions;
using Waher.Script;
using Waher.Script.Abstraction.Elements;

namespace Waher.Content.Markdown.Consolidation
{
	/// <summary>
	/// Generates a script result from the content in a consolidator, once all sources have reported their content. Until then,
	/// the content available can be previewed.
	///
	/// Sources can report content much faster than a preview is generated, rendered and presented, especially if it contains
	/// graphs or diagrams. For this reason, reports are processed in the background, one at a time, always using the most recent
	/// content. All content received while a report is being processed is included in the next report. The steps in between are
	/// ignored. Once all sources have reported their content, only the final result remains to be generated.
	///
	/// If the names of the sources are provided, the reporter knows which ones it is waiting for. It can then be told when one of
	/// them becomes unavailable, and does not wait for it.
	/// </summary>
	public class ConsolidationReporter
	{
		private readonly TaskCompletionSource<IElement> result = new TaskCompletionSource<IElement>(TaskCreationOptions.RunContinuationsAsynchronously);
		private readonly object synchObj = new object();
		private readonly Consolidator consolidator;
		private readonly HashSet<string> remainingSources;
		private readonly Expression expression;
		private readonly Variables variables;
		private readonly int nrSources;
		private readonly bool preview;
		private bool newContent = false;
		private bool completed = false;
		private bool processing = false;

		/// <summary>
		/// Generates a script result from the content in a consolidator, once all sources have reported their content. Until then,
		/// the content available can be previewed.
		/// </summary>
		/// <param name="Consolidator">Consolidator of content.</param>
		/// <param name="NrSources">Number of sources that are expected to report content. If zero, the number is not known.</param>
		/// <param name="Preview">If content should be previewed, as sources report it.</param>
		/// <param name="Expression">Expression being executed.</param>
		/// <param name="Variables">Variables collection receiving the previews.</param>
		public ConsolidationReporter(Consolidator Consolidator, int NrSources, bool Preview, Expression Expression, Variables Variables)
			: this(Consolidator, NrSources, null, Preview, Expression, Variables)
		{
		}

		/// <summary>
		/// Generates a script result from the content in a consolidator, once all sources have reported their content. Until then,
		/// the content available can be previewed.
		/// </summary>
		/// <param name="Consolidator">Consolidator of content.</param>
		/// <param name="Sources">Names of the sources that are expected to report content. If there are none, there is nothing to
		/// wait for. Use <see cref="SourceUnavailable(string)"/> if one of them becomes unavailable.</param>
		/// <param name="Preview">If content should be previewed, as sources report it.</param>
		/// <param name="Expression">Expression being executed.</param>
		/// <param name="Variables">Variables collection receiving the previews.</param>
		public ConsolidationReporter(Consolidator Consolidator, IEnumerable<string> Sources, bool Preview, Expression Expression, Variables Variables)
			: this(Consolidator, 0, new HashSet<string>(Sources), Preview, Expression, Variables)
		{
		}

		private ConsolidationReporter(Consolidator Consolidator, int NrSources, HashSet<string> Sources, bool Preview, Expression Expression,
			Variables Variables)
		{
			this.consolidator = Consolidator;
			this.nrSources = NrSources;
			this.remainingSources = Sources;
			this.preview = Preview;
			this.expression = Expression;
			this.variables = Variables;

			this.consolidator.Added += this.Consolidator_AddedOrUpdated;
			this.consolidator.Updated += this.Consolidator_AddedOrUpdated;
			this.consolidator.Disposed += this.Consolidator_Disposed;
		}

		/// <summary>
		/// Previews the content available. The method returns before the preview has been generated.
		/// </summary>
		public void PreviewContent()
		{
			this.Report(false);
		}

		/// <summary>
		/// Reports that a source has become unavailable. The reporter stops waiting for it. Content the source has already reported is
		/// kept. The call has no effect if the names of the sources were not provided when the reporter was created.
		/// </summary>
		/// <param name="Source">Name of source.</param>
		public void SourceUnavailable(string Source)
		{
			lock (this.synchObj)
			{
				if (this.remainingSources is null || !this.remainingSources.Remove(Source) || this.remainingSources.Count > 0)
					return;
			}

			this.Report(true);
		}

		/// <summary>
		/// Waits for all sources to report their content, and returns the result.
		/// </summary>
		/// <param name="TimeoutMilliseconds">Maximum time to wait for sources to report their content, in milliseconds. When this
		/// time has passed, or if the consolidator is disposed, the result is generated using the content available.</param>
		/// <returns>Consolidated result.</returns>
		public async Task<IElement> WaitForResult(int TimeoutMilliseconds)
		{
			if (await this.HaveAllReported())	// There might be nothing to wait for.
				this.Report(true);

			using (CancellationTokenSource Cancel = new CancellationTokenSource())
			{
				Task Timeout = Task.Delay(TimeoutMilliseconds, Cancel.Token);

				if (await Task.WhenAny(this.result.Task, Timeout) == Timeout)
					this.Report(true);
				else
					Cancel.Cancel();
			}

			return await this.result.Task;
		}

		private async Task Consolidator_AddedOrUpdated(object Sender, SourceEventArgs e)
		{
			if (await this.HaveAllReported())
				this.Report(true);
			else if (this.preview)
				this.Report(false);
		}

		/// <summary>
		/// Checks if all sources that are expected to report content have done so.
		/// </summary>
		/// <returns>If all sources have reported their content.</returns>
		private async Task<bool> HaveAllReported()
		{
			if (this.remainingSources is null)
				return this.nrSources > 0 && await this.consolidator.GetNrReportedSources() >= this.nrSources;

			string[] Reported = await this.consolidator.GetReportedSources();

			lock (this.synchObj)
			{
				this.remainingSources.ExceptWith(Reported);
				return this.remainingSources.Count == 0;
			}
		}

		private Task Consolidator_Disposed(object Sender, EventArgs e)
		{
			this.Report(true);
			return Task.CompletedTask;
		}

		/// <summary>
		/// Makes sure the current content is reported. If a report is being processed, a new report follows it.
		/// </summary>
		/// <param name="Final">If the content is final (true), or a preview (false).</param>
		private void Report(bool Final)
		{
			lock (this.synchObj)
			{
				if (this.completed)
					return;

				if (Final)
					this.completed = true;
				else
					this.newContent = true;

				if (this.processing)
					return;

				this.processing = true;
			}

			Task _ = Task.Run(this.ProcessReports);
		}

		/// <summary>
		/// Checks what to report next.
		/// </summary>
		/// <param name="Final">If the content is final (true), or a preview (false).</param>
		/// <returns>If there is something to report.</returns>
		private bool TryGetNextReport(out bool Final)
		{
			lock (this.synchObj)
			{
				Final = this.completed;

				if (!Final && !this.newContent)
				{
					this.processing = false;
					return false;
				}

				this.newContent = false;
				return true;
			}
		}

		private bool IsCompleted
		{
			get
			{
				lock (this.synchObj)
				{
					return this.completed;
				}
			}
		}

		private async Task ProcessReports()
		{
			while (this.TryGetNextReport(out bool Final))
			{
				if (!Final && !this.variables.HandlesPreview)
					continue;

				try
				{
					string Markdown = await this.consolidator.GenerateMarkdownAsync();
					IElement Result = await FromMarkdown.Evaluate(Markdown, null);

					if (Final)
					{
						this.Completed();
						this.result.TrySetResult(Result);
						return;
					}

					if (!this.IsCompleted)	// If completed in the meantime, the preview is outdated.
						await this.variables.Preview(this.expression, Result);
				}
				catch (Exception ex)
				{
					if (Final)
					{
						this.Completed();
						this.result.TrySetException(ex);
						return;
					}

					// Errors in previews are ignored. If they remain, they are reported with the final result.
				}
			}
		}

		private void Completed()
		{
			this.consolidator.Added -= this.Consolidator_AddedOrUpdated;
			this.consolidator.Updated -= this.Consolidator_AddedOrUpdated;
			this.consolidator.Disposed -= this.Consolidator_Disposed;
		}
	}
}
