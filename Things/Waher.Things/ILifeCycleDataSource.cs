using Waher.Events;

namespace Waher.Things
{
	/// <summary>
	/// Interface for data sources that report when nodes with a provisioned life cycle are destroyed.
	/// </summary>
	public interface ILifeCycleDataSource : IDataSource
	{
		/// <summary>
		/// Event raised when a provisioned node has been destroyed, regardless of what caused it to be destroyed. When descendants
		/// are destroyed together with a node, the event is raised for each one of them that is provisioned.
		/// </summary>
		event EventHandlerAsync<ILifeCycleManagement> OnNodeDestroyed;
	}
}
