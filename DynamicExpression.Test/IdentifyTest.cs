using DynamicExpression.Model;
using DynamicExpresso;

namespace DynamicExpression.Test
{
	public class Tests
	{
		[SetUp]
		public void Setup()
		{
		}

		private DynamicExpression.Model.Container container = new DynamicExpression.Model.Container()
		{
			ContainerId = "4800480000000001",
			ContainerName = "0122081600119",
			Status = Status.Active,
			CurrentStatus = new CurrentStatus()
			{
				CurrentStatusId = "48004900000001",
				Step = new WorkflowStep()
				{
					WorkflowStepId = "4800500000001",
					WorkflowStepName = "步骤1",
					Workflow = new Workflow()
					{
						WorkflowId = "4800510000001",
						WorkflowName = "基础流程",
						Steps = new List<WorkflowStep>() {
										new WorkflowStep(){
											WorkflowStepName = "步骤1",
										},
										new WorkflowStep(){
											WorkflowStepName = "步骤2",
										},
										new WorkflowStep(){
											WorkflowStepName = "步骤3",
										}
								 }
					}
				}
			}
		};


		[Test]
		public void Assignment_Test()
		{
			Interpreter interpreter = new Interpreter();

			string expressionText = "5   +    (2    +3      ).ToString()";

			Lambda lambda = interpreter.Parse(expressionText);
			object o = lambda.Invoke();

			Assert.Pass();
		}

		[Test]
		public void Lambda_Member_Test()
		{
			Interpreter interpreter = new Interpreter();

			Parameter parameter = new Parameter("Container", container);

			string expressionText = "it.CurrentStatus.Step.Workflow.Steps[0].WorkflowStepName";

			Lambda lambda = interpreter.Parse(expressionText,parameter);
			object o = lambda.Invoke(container);
		}
	}
}
