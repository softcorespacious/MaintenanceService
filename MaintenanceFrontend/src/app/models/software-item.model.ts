import { LabName, Status } from '../constants/maintenance.constants';

export interface SoftwareItem {
  id: string;                // MongoDB ObjectId
  softwareName: string;
  labName: LabName;
  version: string;
  licenseKey: string;        // masked as "****" for non-Admin roles
  installationDate: string;  // ISO UTC datetime
  expiryDate: string;        // ISO UTC datetime
  installedBy: string;
  createdAt: string;
  updatedAt: string;
  status: Status;            // computed: Active | Expiring Soon | Expired
}

export interface CreateSoftwareDto {
  softwareName: string;
  labName: LabName;
  version: string | null;
  licenseKey: string | null;
  installationDate: string;
  expiryDate: string;
}

export interface UpdateSoftwareDto {
  softwareName?: string | null;
  labName?: LabName | null;
  version?: string | null;
  licenseKey?: string | null;
  installationDate?: string | null;
  expiryDate?: string | null;
}
