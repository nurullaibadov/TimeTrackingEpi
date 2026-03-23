namespace TimeTracking.Domain.Enums;
public enum UserRole { SuperAdmin=1,Admin=2,Manager=3,Employee=4 }
public enum ProjectStatus { Active=1,Paused=2,Completed=3,Cancelled=4 }
public enum TaskStatus { Todo=1,InProgress=2,Review=3,Done=4,Cancelled=5 }
public enum TaskPriority { Low=1,Medium=2,High=3,Critical=4 }
public enum TimeEntryStatus { Active=1,Stopped=2,Submitted=3,Approved=4,Rejected=5 }
public enum LeaveType { Annual=1,Sick=2,Unpaid=3,Other=4 }
public enum LeaveStatus { Pending=1,Approved=2,Rejected=3 }
