using Microsoft.VisualStudio.TestTools.UnitTesting;
using System.ComponentModel;
using System.Numerics;
using System.Threading.Tasks;
using Waher.Script.Objects;

namespace Waher.Script.Test
{
	[TestClass]
	public class ScriptMatrixTests
	{
		[TestMethod]
		public async Task DoubleMatrix_Test_01_Multiply()
		{
			await ScriptEvaluationTests.Test("[[1,2,3],[2,3,4]]*[[3,4],[4,5],[5,6]]",
				new double[,]
				{
					{ 26, 32 },
					{ 38, 47 }
				});
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_02_Inverse()
		{
			await ScriptEvaluationTests.Test("inv([[1,2],[3,4]])",
				new double[,]
				{
					{ -2, 1 },
					{ 1.5, -0.5 }
				});
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_03_Reduce()
		{
			await ScriptEvaluationTests.Test("reduce([[1,2,3,4],[2,3,4,5],[3,4,5,6]])",
				new double[,]
				{
					{ 1, 4d/3, 5d/3, 2 },
					{ 0, 1, 2, 3 },
					{ 0, 0, 1, 2d/3 }
				});
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_04_Eliminate()
		{
			await ScriptEvaluationTests.Test("eliminate([[1,2,3,4],[2,3,4,5],[3,4,5,6]])",
				new double[,]
				{
					{ 1, 0, 0, -4d/3 },
					{ 0, 1, 0, 5d/3 },
					{ 0, 0, 1, 2d/3 }
				});
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_05_Diagonal()
		{
			await ScriptEvaluationTests.Test("diagonal([[1,2,3,4],[2,3,4,5],[3,4,5,6]])",
				new double[] { 1, 3, 5 });
			await ScriptEvaluationTests.Test("diag([[1,2,3,4],[2,3,4,5],[3,4,5,6]])",
				new double[] { 1, 3, 5 });
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_06_Diagonal()
		{
			await ScriptEvaluationTests.Test("trace([[1,2,3,4],[2,3,4,5],[3,4,5,6]])", 9);
			await ScriptEvaluationTests.Test("tr([[1,2,3,4],[2,3,4,5],[3,4,5,6]])", 9);
		}

		[TestMethod]
		public async Task DoubleMatrix_Test_07_Determinant()
		{
			await ScriptEvaluationTests.Test("determinant([[3,8],[4,6]])", -14);
			await ScriptEvaluationTests.Test("det([[1,2],[3,4]])", -2);
			await ScriptEvaluationTests.Test("determinant([[4,6],[3,8]])", 14);
			await ScriptEvaluationTests.Test("det([[6,1,1],[4,-2,5],[2,8,7]])", -306);
			await ScriptEvaluationTests.Test("det([[4,3,4,2],[8,7,5,3],[4,3,8,5],[4,3,4,3]])", 16);
		}

		[TestMethod]
		public async Task ComplexMatrix_Test_01_Multiply()
		{
			await ScriptEvaluationTests.Test("[[i,2,3],[2,3,4]]*[[3*i,4],[4,5],[5,6]]",
				new Complex[,]
				{
					{ new Complex(20, 0), new Complex(28, 4) },
					{ new Complex(32, 6), new Complex(47, 0) }
				});

			await ScriptEvaluationTests.Test("[[1,2*i,3],[2,3,4]]*[[3,4],[4,5],[5*i,6]]",
				new Complex[,]
				{
					{ new Complex(3, 23), new Complex(22, 10) },
					{ new Complex(18, 20), new Complex(47, 0) }
				});
		}

		[TestMethod]
		public async Task ObjectMatrix_Test_01_Multiply()
		{
			await ScriptEvaluationTests.Test("[[1,2,3],[2,3,4*i]]*[[3,4],[4,5],[5,6]]",
				new Complex[,]
				{
					{ new Complex(26, 0), new Complex(32, 0) },
					{ new Complex(18, 20), new Complex(23, 24) }
				});
		}

		[TestMethod]
		public async Task ObjectMatrix_Test_02_Inverse()
		{
			await ScriptEvaluationTests.Test("inv([[#1,#2],[#3,#4]])",
				new object[,]
				{
					{ new BigInteger(-2), new BigInteger(1) },
					{ new RationalNumber(3, 2), new RationalNumber(-1, 2) }
				});
		}

		/// <summary>
		/// Rows of a matrix are remembered, once they have been used. They must follow the elements, when these are assigned.
		/// Columns are written first when referring to elements.
		/// </summary>
		[TestMethod]
		[DataRow("A:=[[1,2],[3,4]]", "A[0,0]:=9", "[foreach R in A do Sum(R)]", "[11, 7]")]
		[DataRow("A:=[[1,2],[3,4]]", "A[0,]:=[8,9]", "[foreach R in A do Sum(R)]", "[10, 13]")]
		[DataRow("A:=[[1,2],[3,4]]", "A[,0]:=[8,9]", "[foreach R in A do Sum(R)]", "[17, 7]")]
		[DataRow("A:=[[true,false],[false,false]]", "A[0,1]:=true", "[foreach R in A do R[0]]", "[⊤,⊤]")]
		[DataRow("A:=[[i,2],[3,4]]", "A[0,1]:=2*i", "[foreach R in A do Im(R[0])]", "[1, 2]")]
		[DataRow("A:=[['a','b'],['c','d']]", "A[0,0]:='x'", "[foreach R in A do R[0]]", "[\"x\",\"c\"]")]
		[DataRow("A:=[['a','b'],['c','d']]", "A[,1]:=['y','z']", "[foreach R in A do R[0]]", "[\"a\",\"y\"]")]
		public async Task Matrix_Test_01_RowsAfterAssignment(string Definition, string Assignment, string Rows, string Expected)
		{
			Variables Variables = [];

			await new Expression(Definition).EvaluateAsync(Variables);
			await new Expression(Rows).EvaluateAsync(Variables);
			await new Expression(Assignment).EvaluateAsync(Variables);

			object Result = await new Expression(Rows).EvaluateAsync(Variables);
			Assert.AreEqual(Expected, Expression.ToExpressionString(Result));
		}

		/// <summary>
		/// Vectors with elements of different types.
		/// </summary>
		[TestMethod]
		[DataRow("A:=['a',true];A[0]:='b';Str(A)", "[\"b\",\"⊤\"]")]
		[DataRow("A:=['a',true];A[1]:=7;A", "[\"a\",7]")]
		[DataRow("A:=[['a',1],['b',2]];A[1,1]:='c';Str(A[1,0]+A[1,1])", "1c")]
		[DataRow("Count({[['a',1],['b',2]]})", "1")]
		public async Task Vector_Test_01_DifferentTypes(string Script, string Expected)
		{
			object Result = await Expression.EvalAsync(Script);
			Assert.AreEqual(Expected, Result is string s ? s : Expression.ToExpressionString(Result));
		}
	}
}