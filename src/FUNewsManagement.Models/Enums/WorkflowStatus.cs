namespace FUNewsManagement.Models.Enums;

/// <summary>
/// Trạng thái quy trình duyệt bài.
/// </summary>
public enum WorkflowStatus : byte
{
    Draft = 0,
    Pending = 1,
    Approved = 2,
    Rejected = 3,
    Published = 4
}
