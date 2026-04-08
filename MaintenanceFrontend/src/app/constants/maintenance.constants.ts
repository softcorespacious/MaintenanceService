export const LAB_NAMES = ['Lab A', 'Lab B', 'Lab C', 'Lab D', 'Server Room'] as const;
export const EQUIPMENT_TYPES = ['Computer', 'Printer', 'LCD', 'AC', 'Digital Board'] as const;
export const CONDITIONS = ['Good', 'Needs Repair', 'Decommissioned'] as const;
export const STATUSES = ['Active', 'Expiring Soon', 'Expired'] as const;
export const ROLES = ['Admin', 'HOD', 'Instructor', 'TechnicalStaff', 'Student'] as const;

export type LabName = typeof LAB_NAMES[number];
export type EquipmentType = typeof EQUIPMENT_TYPES[number];
export type Condition = typeof CONDITIONS[number];
export type Status = typeof STATUSES[number];
export type Role = typeof ROLES[number];
