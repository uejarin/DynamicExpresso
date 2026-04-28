namespace DynamicExpression.Model
{

	public enum Status
	{
		Active = 1,
		Closed = 2,

	}
	public class Container
	{
		/// <summary>
		/// 批次
		/// </summary>
		public string ContainerId { get; set; } = string.Empty;
		/// <summary>
		/// 批次名称
		/// </summary>
		public string ContainerName { get; set; } = string.Empty;
		/// <summary>
		/// 批次状态
		/// </summary>
		public Status Status { get; set; }

		public CurrentStatus CurrentStatus { get; set; }
	}

	/// <summary>
	/// 批次状态
	/// </summary>
	public class CurrentStatus
	{
		/// <summary>
		/// ID
		/// </summary>
		public string CurrentStatusId { get; set; } = string.Empty;

		public WorkflowStep Step { get; set; }
	}

	public class WorkflowStep
	{
		public string WorkflowStepId { get; set; }
		public string WorkflowStepName { get; set; }
		public Workflow Workflow { get; set; }
	}


	public class Workflow
	{
		public string WorkflowId { get; set; }

		public string WorkflowName { get; set; }

		public List<WorkflowStep> Steps { get; set; }
	}
}
