# Online Governmental Documents Issue System

A university C# Object-Oriented Programming (OOP) project that allows citizens to request governmental documents, apply digital-service discounts, and pay using an e-wallet. Administrators manage the document catalogue and view service requests, payments, and financial reports.

The project uses a console interface and JSON files for persistent storage. The implementation follows the submitted class diagram and sequence diagrams.

## Team

- Abdalrahman Ali Mohammad Malkawi
- Khaled Tariq Ahmad Qawasmeh
- Mohammed Belal Hussein Banikhaled

## Technology

- C# Console Application
- .NET 8 (recommended; use the version agreed by the group)
- `System.Text.Json` for reading and writing files
- StarUML for UML diagrams
- Git for group collaboration

No external packages or database server are required.

## Getting Started

If the project has not been created yet, run the following commands in an empty working directory:

```bash
dotnet new console -n GovernmentalDocumentsSystem -f net8.0
cd GovernmentalDocumentsSystem
```

Once the source files are in the project directory, build and run it:

```bash
dotnet build
dotnet run
```

Run the application from the directory containing its `.csproj` file so that all members use the same relative `Data/` path.

## Project Structure

```text
GovernmentalDocumentsSystem/
├── GovernmentalDocumentsSystem.csproj
├── Program.cs
├── GovernmentSystem.cs
├── ConsoleUI.cs
├── JsonStorage.cs
├── User.cs
├── Citizen.cs
├── Administrator.cs
├── Document.cs
├── Application.cs
├── ServiceRequest.cs
├── Payment.cs
├── README.md
└── Data/                   # Created on first run
    ├── citizens.json
    ├── documents.json
    ├── applications.json
    ├── requests.json
    └── payments.json
```

## Class Responsibilities

| Class | Responsibility |
| --- | --- |
| `User` | Abstract base class for credentials and role-specific menu options. |
| `Citizen` | Represents a citizen, their e-wallet balance, and citizen file operations. |
| `Administrator` | Represents the single administrator and their menu options. |
| `Document` | Represents a document type, category, fee, and catalogue file operations. |
| `Application` | Stores selected document IDs, citizen name, subtotal, and application file operations. |
| `ServiceRequest` | Represents a submitted application, request status, discount, delivery fee, total, and request file operations. |
| `Payment` | Records a payment and provides payment file operations. |
| `JsonStorage` | Generic static methods for loading, saving, and initializing JSON files. |
| `ConsoleUI` | Displays menus and records, and handles console input. |
| `GovernmentSystem` | Coordinates authentication, menus, and all use-case workflows. |

`Program.cs` starts the application by creating a `GovernmentSystem` instance and calling `Run()`.

Keep repository operations inside their relevant entity classes, UI operations inside `ConsoleUI`, and file-handling code inside `JsonStorage`. Avoid duplicating JSON read/write code in `GovernmentSystem`.

## User Interface

### Main Menu

1. Login as ADMIN
2. Login as CITIZEN
3. Close Program

### Citizen Menu

1. Create Application
2. Update Application
3. View Applications
4. Submit Service Request
5. Pay for Service Request
6. Logout

### Administrator Menu

1. Add New Document
2. View All Service Requests
3. View All Documents
4. View All Payments
5. View Financial Report
6. Logout

Only the currently logged-in user's menu should be displayed. Logout returns to the main menu. Follow the provided UI guide for the numbering and prompts. The assignment requires validation of credentials only; other inputs are assumed to be correct.

## Persistent Storage

Files contain JSON arrays. Create the `Data/` directory and initialize the following files only when they do not already exist.

| File | Record properties |
| --- | --- |
| `citizens.json` | name, password, balance |
| `documents.json` | id, name, category, fee |
| `applications.json` | id, citizenName, documentIds, subtotal |
| `requests.json` | requestNumber, applicationId, citizenName, status, destination, totalAmount, discountAmount, deliveryFee |
| `payments.json` | id, requestNumber, amount |

Use `List<T>` when loading and saving records. Use `decimal` for fees, discounts, totals and balances. Use serializable public properties with compatible constructors and a consistent JSON naming convention (camelCase is recommended).

An example application:

```json
[
  {
    "id": "A1",
    "citizenName": "huda",
    "documentIds": ["G5", "G6"],
    "subtotal": 55
  }
]
```

One citizen can have multiple applications. The document IDs reference records in the document catalogue. There is no separate administrator file; the assignment provides one fixed administrator.

### Initial Citizens

| Name | Password | Balance (JOD) |
| --- | --- | ---: |
| huda | 11 | 150 |
| zaid | 22 | 90 |
| salma | 33 | 200 |
| majed | 44 | 120 |

Administrator test credentials: username `ad`, password `0`. These are assignment-provided demo credentials, not production credentials.

### Initial Documents

| ID | Document | Category | Fee (JOD) |
| --- | --- | --- | ---: |
| G1 | Birth Certificate | Civil Status | 2 |
| G2 | Marriage Certificate | Civil Status | 3 |
| G3 | Family Book Copy | Civil Status | 5 |
| G4 | Good Conduct Certificate | Legal | 4 |
| G5 | Driving License Renewal | Transport | 20 |
| G6 | Vehicle Registration | Transport | 35 |
| G7 | Business License Extract | Commercial | 12 |
| G8 | Tax Clearance Certificate | Commercial | 8 |

Applications, requests, and payments start with empty arrays. Do not reset existing files when restarting the program.

## Business Rules

- Application subtotal is the sum of the selected document fees.
- A 10% digital-service discount applies only when the subtotal exceeds 30 JOD.
- Delivery fees are added after deducting the discount.
- A submitted application becomes a service request with the status `pending`. The selected application is deleted from the application file.
- Paying a pending request deducts the total from the citizen's balance, changes the request status to `issued`, and creates a payment record.
- A citizen can access only their own applications and pending requests.
- The financial report sums discounts and delivery fees across all requests and amounts across all payment records.

| Destination | Delivery fee (JOD) |
| --- | ---: |
| Amman | 2 |
| Irbid | 3 |
| Zarqa | 3 |
| Karak | 4 |
| Aqaba | 6 |

`TotalAmount = Subtotal - DiscountAmount + DeliveryFee`

## Implementation Checklist

### Phase 1 — Shared Foundation

- [ ] Create the console project.
- [ ] Create all ten class files using the submitted class diagram.
- [ ] Agree on the exact properties, method signatures, and file paths before dividing the work.
- [ ] Create stubs for the GovernmentSystem methods so each member can implement their assigned features.

### Phase 2 — JSON and Users

- [ ] Implement `JsonStorage.Load<T>()`, `Save<T>()`, and `Initialize<T>()`.
- [ ] Implement `User`, `Citizen`, and `Administrator`.
- [ ] Implement `GetByName()`, `Save()`, `DeductBalance()`, `VerifyCredentials()`, and role-specific menus.
- [ ] Test that saved citizen data survives a restart.

### Phase 3 — Documents and Applications

- [ ] Implement `Document.GetAll()`, `GetById()`, and `Add()`.
- [ ] Implement `Application.AddDocument()`, `RemoveDocument()`, and `GetDocuments()`.
- [ ] Implement `RecalculateSubtotal()`, `GetByCitizen()`, `GetById()`, `Save()`, and `Delete()`.
- [ ] Test adding and removing documents and recalculating the subtotal.

### Phase 4 — Requests and Payments

- [ ] Implement the `ServiceRequest` constructor and initial pending status.
- [ ] Implement `CalculateDiscount()`, `CalculateDeliveryFee()`, and `CalculateTotal()`.
- [ ] Implement `MarkAsIssued()`, `GetAll()`, `GetPendingByCitizen()`, `GetPendingByNumber()`, and `Save()`.
- [ ] Implement `Payment.GetAll()` and `Add()`.

### Phase 5 — Console UI and System Management

- [ ] Implement ConsoleUI input methods: `ReadChoice()`, `ReadString()`, `ReadDecimal()`, `SelectDocuments()`, `SelectDestination()`, `SelectCategory()`.
- [ ] Implement ConsoleUI output methods: `DisplayMenu()`, `ShowMessage()`, `DisplayDocuments()`, `DisplayApplications()`, `DisplayRequests()`, `DisplayPayments()`.
- [ ] Implement `GovernmentSystem.InitializeData()`, `Run()`, `Login()`, `Logout()`, and `RunUserMenu()`.
- [ ] Implement `HandleCitizenChoice()` and `HandleAdministratorChoice()`.

### Phase 6 — Use-Case Methods

| Done | Method in GovernmentSystem | Workflow |
| --- | --- | --- |
| [ ] | CreateApplication | Display documents, select IDs until 0, enter application ID, create application, calculate subtotal, save. |
| [ ] | UpdateApplication | Display own applications, select application, choose add/remove, display eligible documents, update, recalculate, save. |
| [ ] | ViewApplications | Retrieve and display the current citizen's applications. |
| [ ] | SubmitServiceRequest | Select application, enter request number, select destination, calculate total, delete application, save pending request. |
| [ ] | PayForServiceRequest | Display own pending requests, select request number, deduct and save balance, mark and save issued request, enter payment ID, save payment. |
| [ ] | AddNewDocument | Enter document ID, name, category, and fee; create and save document. |
| [ ] | ViewAllServiceRequests | Retrieve and display pending and issued requests. |
| [ ] | ViewAllDocuments | Retrieve and display the complete catalogue. |
| [ ] | ViewAllPayments | Retrieve and display payment records. |
| [ ] | ViewFinancialReport | Calculate and display total digital-service discounts, delivery fees, and payments. |

Add Document and Remove Document are the two branches of Update Application, not additional main-menu choices. For document categories use 1–5: Civil Status, Legal, Transport, Commercial, Educational. For destinations use 1–5 in the order listed above.

## Suggested Team Division

Assign the three roles between the group members before implementation.

| Member | Classes | GovernmentSystem responsibilities |
| --- | --- | --- |
| Member 1 | User, Citizen, Administrator, JsonStorage, ConsoleUI | Initialization, authentication, menus and login/logout |
| Member 2 | Document, Application | Create Application, Update Application, View Applications, Add New Document, View All Documents |
| Member 3 | ServiceRequest, Payment | Submit Service Request, Pay for Service Request, View All Service Requests, View All Payments, View Financial Report |

Commit the shared skeleton first. Each member should use their own Git branch, modify only their assigned methods, and merge their work after testing. Coordinate changes to `GovernmentSystem.cs` and `ConsoleUI.cs` to avoid conflicts.

## Phase 7 — Testing

Using the initial data, test the following scenario:

1. Login as `huda` using password `11`.
2. Create application `A1` containing G5 and G6.
3. Verify the subtotal is 55 JOD.
4. Submit the application as request `R1` with destination Irbid.
5. Confirm A1 is deleted from the applications file and R1 has status `pending`.
6. Pay for R1 and enter payment ID `P1`.
7. Verify the request status becomes `issued`.
8. Logout and login as the administrator to view the document catalogue, requests, payments, and report.
9. Restart the program and verify the saved data has not been reset.

| Expected result | Value |
| --- | ---: |
| Subtotal | 55 JOD |
| Digital-service discount | 5.50 JOD |
| Delivery fee | 3 JOD |
| Payment total | 52.50 JOD |
| Remaining citizen balance | 97.50 JOD |

Additional checks:

- [ ] Valid and invalid login for both user roles.
- [ ] Citizen cannot view another citizen's applications or pay their requests.
- [ ] Adding and removing application documents recalculates the subtotal.
- [ ] No discount at exactly 30 JOD; 10% discount above 30 JOD.
- [ ] Each destination applies the correct delivery fee.
- [ ] Issued requests are not included in the pending payment list.
- [ ] New administrator-created documents appear in the citizen catalogue.
- [ ] Financial totals match the stored records.
- [ ] Logout and restart preserve persisted data.
- [ ] The project builds and runs successfully on all three members' computers.

## Final Submission

- [ ] Verify the implementation matches the submitted UML diagrams and the provided UI guidelines.
- [ ] Ensure every required use case is implemented.
- [ ] Verify JSON persistence.
- [ ] Build and run the complete project.
- [ ] Make sure each group member understands the entire system and can explain their code.

This README describes the planned implementation; tick off each task as the group completes it.
