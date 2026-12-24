// Shapes from specs/001-team-leave-tracker/contracts/api.md
export type LeaveType = 'Annual' | 'Sick';
export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected';

export interface Employee {
  id: number;
  name: string;
  managerId: number | null;
  isManager: boolean;
}

export interface Balance {
  employeeId: number;
  year: number;
  allowance: number;
  approvedDays: number;
  remaining: number;
}

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  startDate: string;
  endDate: string;
  type: LeaveType;
  reason: string | null;
  workingDays: number;
  status: LeaveStatus;
  managerComment: string | null;
  createdAt: string;
  decidedAt: string | null;
}

export interface PendingRequest extends LeaveRequest {
  remainingBalance: number;
  teamMembersOff: number;
}

export interface CreateLeaveRequest {
  employeeId: number;
  startDate: string | null;
  endDate: string | null;
  type: LeaveType;
  reason: string | null;
}

export interface ApproveRequest {
  managerId: number;
}

export interface RejectRequest {
  managerId: number;
  comment: string;
}
