# MaintenanceService API Contract

## Service Info

- **Service**: `MaintenanceService`
- **Port**: `5005`
- **Base URL**: `http://localhost:5005`

## Gateway Headers (required)

The Node.js API Gateway **must forward these headers on every request**:

- **`X-User-Role`**: one of `Admin`, `HOD`, `Instructor`, `TechnicalStaff`, `Student`
- **`X-User-Id`**: the authenticated user’s ID (string)

> Note: This service trusts gateway-authenticated requests and does not re-authenticate JWTs itself.

## Shared Constants (subject to change — see `Constants/MaintenanceConstants.cs`)

These values are enforced by DTO validation and used for filtering/status computation.

### LabNames
```text
Lab A
Lab B
Lab C
Lab D
Server Room
```

### EquipmentTypes
```text
Computer
Printer
LCD
AC
Digital Board
```

### Condition
```text
Good
Needs Repair
Decommissioned
```

### Status (computed, not stored)
```text
Active
Expiring Soon
Expired
```

## Endpoints

### Health

#### GET `/api/maintenance/health`

- **Auth/roles**: No role restriction
- **Query params**: none
- **Request body**: none
- **Responses**:
  - **200 OK**
    - Body:
      - `status`: `"healthy"`
      - `service`: `"MaintenanceService"`
      - `timestamp`: UTC timestamp (ISO-8601)

Example response:

```json
{
  "status": "healthy",
  "service": "MaintenanceService",
  "timestamp": "2026-04-02T12:00:00Z"
}
```

---

## Software Inventory (`/api/software`)

### Data shapes

#### CreateSoftwareDto (request)

```json
{
  "softwareName": "string",
  "labName": "Lab A | Lab B | Lab C | Lab D | Server Room",
  "version": "string | null",
  "licenseKey": "string | null",
  "installationDate": "UTC datetime",
  "expiryDate": "UTC datetime (must be in the future)"
}
```

#### UpdateSoftwareDto (request)

All fields optional:

```json
{
  "softwareName": "string | null",
  "labName": "Lab A | Lab B | Lab C | Lab D | Server Room | null",
  "version": "string | null",
  "licenseKey": "string | null",
  "installationDate": "UTC datetime | null",
  "expiryDate": "UTC datetime | null"
}
```

#### SoftwareResponseDto (response)

```json
{
  "id": "string",
  "softwareName": "string",
  "labName": "string",
  "version": "string | null",
  "licenseKey": "string | null (masked as \"****\" for non-Admin roles)",
  "installationDate": "UTC datetime",
  "expiryDate": "UTC datetime",
  "installedBy": "string",
  "createdAt": "UTC datetime",
  "updatedAt": "UTC datetime",
  "status": "Active | Expiring Soon | Expired"
}
```

> Note: masking is role-based. Controllers pass `X-User-Role` into mapping/masking so non-Admin callers never receive the raw key.

### GET `/api/software`

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin` (others: **403**)
- **Query params**:
  - `labName` (optional): must match one of **LabNames**
  - `status` (optional): must match one of **Status**
- **Request body**: none
- **Responses**:
  - **200 OK**: `SoftwareResponseDto[]` (empty list returns `[]`, never 404)
  - **403 Forbidden**: if role not allowed
  - **500 Internal Server Error**: `{ "error": "An unexpected error occurred." }`

Sample response for **GET** `/api/software?status=Expired`:

```json
[
  {
    "id": "661234567890abcdef012345",
    "softwareName": "Example IDE",
    "labName": "Lab B",
    "version": "1.2.3",
    "licenseKey": "****",
    "installationDate": "2026-03-01T00:00:00Z",
    "expiryDate": "2026-03-15T00:00:00Z",
    "installedBy": "u-123",
    "createdAt": "2026-03-01T00:00:00Z",
    "updatedAt": "2026-03-01T00:00:00Z",
    "status": "Expired"
  }
]
```

### GET `/api/software/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Path params**:
  - `id`: MongoDB ObjectId string
- **Responses**:
  - **200 OK**: `SoftwareResponseDto`
  - **404 Not Found**: not found or soft-deleted
  - **403 Forbidden**
  - **500 Internal Server Error**

### POST `/api/software`

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Request body**: `CreateSoftwareDto`
- **Behavior**:
  - Uses `X-User-Id` to set `installedBy`
  - Server sets `createdAt` and `updatedAt` (UTC)
- **Responses**:
  - **201 Created**: `SoftwareResponseDto` + `Location` header (`/api/software/{id}`)
  - **400 Bad Request**: validation errors (model state)
  - **403 Forbidden**
  - **500 Internal Server Error**

### PUT `/api/software/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Request body**: `UpdateSoftwareDto`
- **Responses**:
  - **200 OK**: updated `SoftwareResponseDto`
  - **404 Not Found**: not found or soft-deleted
  - **400 Bad Request**: validation errors (model state)
  - **403 Forbidden**
  - **500 Internal Server Error**

### DELETE `/api/software/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Admin` only
- **Behavior**: soft delete (`isDeleted=true`)
- **Responses**:
  - **204 No Content**: deleted
  - **404 Not Found**
  - **403 Forbidden**
  - **500 Internal Server Error**

---

## Hardware Inventory (`/api/hardware`)

### Data shapes

#### CreateHardwareDto (request)

```json
{
  "equipmentId": "string",
  "equipmentType": "Computer | Printer | LCD | AC | Digital Board",
  "labName": "Lab A | Lab B | Lab C | Lab D | Server Room",
  "brand": "string | null",
  "purchaseDate": "UTC datetime",
  "warrantyExpiry": "UTC datetime",
  "condition": "Good | Needs Repair | Decommissioned"
}
```

#### UpdateHardwareDto (request)

All fields optional:

```json
{
  "equipmentId": "string | null",
  "equipmentType": "Computer | Printer | LCD | AC | Digital Board | null",
  "labName": "Lab A | Lab B | Lab C | Lab D | Server Room | null",
  "brand": "string | null",
  "purchaseDate": "UTC datetime | null",
  "warrantyExpiry": "UTC datetime | null",
  "condition": "Good | Needs Repair | Decommissioned | null"
}
```

#### HardwareResponseDto (response)

```json
{
  "id": "string",
  "equipmentId": "string",
  "equipmentType": "string",
  "labName": "string",
  "brand": "string | null",
  "purchaseDate": "UTC datetime",
  "warrantyExpiry": "UTC datetime",
  "condition": "string",
  "addedBy": "string",
  "createdAt": "UTC datetime",
  "updatedAt": "UTC datetime",
  "status": "Active | Expiring Soon | Expired"
}
```

### GET `/api/hardware`

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Query params** (all optional):
  - `labName`: one of **LabNames**
  - `status`: one of **Status**
  - `equipmentType`: one of **EquipmentTypes**
- **Responses**:
  - **200 OK**: `HardwareResponseDto[]` (empty list returns `[]`, never 404)
  - **403 Forbidden**
  - **500 Internal Server Error**

Sample response for **GET** `/api/hardware?labName=Lab%20A&status=Expiring%20Soon`:

```json
[
  {
    "id": "661234567890abcdef012346",
    "equipmentId": "PC-LAB-A-01",
    "equipmentType": "Computer",
    "labName": "Lab A",
    "brand": "ExampleBrand",
    "purchaseDate": "2024-04-02T00:00:00Z",
    "warrantyExpiry": "2026-04-10T00:00:00Z",
    "condition": "Good",
    "addedBy": "u-456",
    "createdAt": "2024-04-02T00:00:00Z",
    "updatedAt": "2025-04-02T00:00:00Z",
    "status": "Expiring Soon"
  }
]
```

### GET `/api/hardware/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Responses**:
  - **200 OK**: `HardwareResponseDto`
  - **404 Not Found**
  - **403 Forbidden**
  - **500 Internal Server Error**

### POST `/api/hardware`

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Request body**: `CreateHardwareDto`
- **Behavior**:
  - Uses `X-User-Id` to set `addedBy`
  - Server sets `createdAt` and `updatedAt` (UTC)
- **Responses**:
  - **201 Created**: `HardwareResponseDto` + `Location` header (`/api/hardware/{id}`)
  - **400 Bad Request**: validation errors
  - **403 Forbidden**
  - **500 Internal Server Error**

### PUT `/api/hardware/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Instructor`, `TechnicalStaff`, `Admin`
- **Request body**: `UpdateHardwareDto`
- **Responses**:
  - **200 OK**
  - **404 Not Found**
  - **400 Bad Request**
  - **403 Forbidden**
  - **500 Internal Server Error**

### DELETE `/api/hardware/{id}`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `Admin` only
- **Behavior**: soft delete (`isDeleted=true`)
- **Responses**:
  - **204 No Content**
  - **404 Not Found**
  - **403 Forbidden**
  - **500 Internal Server Error**

### PATCH `/api/hardware/{id}/condition`

Note: {id} is the MongoDB ObjectId (24-character hex string) returned in the `id` field of any GET response. Example: "661f3b2a9e4b2c001f8d4e7a".
Do not use equipmentId (e.g. "PC-LAB-A-01") as a route parameter.

- **Auth/roles**: Allowed roles = `TechnicalStaff`, `Admin`
- **Request body**:

```json
{
  "condition": "Good | Needs Repair | Decommissioned"
}
```

- **Validation**:
  - If `condition` is not one of **Condition**, returns **400 Bad Request**
- **Responses**:
  - **200 OK**: updated `HardwareResponseDto`
  - **400 Bad Request**: invalid condition
  - **404 Not Found**: item not found or deleted
  - **403 Forbidden**
  - **500 Internal Server Error**

---

## For Report Service (UC-16)

To generate equipment/inventory reports, call the **list endpoints** and use query params to filter:

- **Hardware inventory**: **GET** `/api/hardware`
  - Use query params:
    - `labName` to target a lab
    - `equipmentType` to restrict to a type
    - `status` to generate “expiring soon” or “expired” warranty reports
  - Response fields to expect per item:
    - Identifiers: `id`, `equipmentId`
    - Classification: `equipmentType`, `labName`, `condition`
    - Dates: `purchaseDate`, `warrantyExpiry`, `createdAt`, `updatedAt`
    - Computed: `status` (`Active | Expiring Soon | Expired`)

- **Software inventory**: **GET** `/api/software`
  - Use query params:
    - `labName` to target a lab
    - `status` to generate “expiring soon” or “expired” license reports
  - Response fields to expect per item:
    - Identifiers: `id`
    - Classification: `softwareName`, `labName`, `version`
    - Dates: `installationDate`, `expiryDate`, `createdAt`, `updatedAt`
    - Computed: `status`
    - `licenseKey`: may be masked depending on `X-User-Role`

> Report Service should set `X-User-Role: Admin` if it needs unmasked `licenseKey`. Otherwise it will receive `"****"`.

## Changing Constants

All shared string values (labs, equipment types, conditions, roles, status values, headers, and other shared strings) are centralized in:

- `Constants/MaintenanceConstants.cs`

If the team agrees to change any shared values:

1. Update `MaintenanceConstants.cs` first (single source of truth)
2. Update DTO validations/mappings as needed
3. Re-share this `API_CONTRACT.md` with dependent teams (Gateway + Report Service)

