import { LabName, EquipmentType, Condition, Status } from '../constants/maintenance.constants';

export interface HardwareItem {
  id: string;
  equipmentId: string;       // human-readable label e.g. "PC-LAB-A-01"
  equipmentType: EquipmentType;
  labName: LabName;
  brand: string;
  purchaseDate: string;
  warrantyExpiry: string;
  condition: Condition;
  addedBy: string;
  createdAt: string;
  updatedAt: string;
  status: Status;            // computed: Active | Expiring Soon | Expired
}

export interface CreateHardwareDto {
  equipmentId: string;
  equipmentType: EquipmentType;
  labName: LabName;
  brand: string | null;
  purchaseDate: string;
  warrantyExpiry: string;
  condition: Condition;
}

export interface UpdateHardwareDto {
  equipmentId?: string | null;
  equipmentType?: EquipmentType | null;
  labName?: LabName | null;
  brand?: string | null;
  purchaseDate?: string | null;
  warrantyExpiry?: string | null;
  condition?: Condition | null;
}
