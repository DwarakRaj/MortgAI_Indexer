# MortgAI Indexer™ - MVP User Stories

## Epic 1: Document Upload & Storage

### US-01: Upload Mortgage Document

**As a** mortgage processor\
**I want to** upload a single PDF document\
**So that** the system can analyze and process it.

**Acceptance Criteria:** - User can upload one PDF file at a time. -
System validates file type (PDF only). - File is stored locally. -
Document metadata is saved in the database.

------------------------------------------------------------------------

## Epic 2: OCR Processing

### US-02: Extract Text from Document

**As a** mortgage processor\
**I want to** convert uploaded PDF into machine-readable text\
**So that** the system can analyze its contents.

**Acceptance Criteria:** - OCR runs automatically after upload. -
Extracted raw text is stored in database. - System logs success/failure
of OCR process.

------------------------------------------------------------------------

## Epic 3: Document Classification

### US-03: Identify Document Type

**As a** mortgage processor\
**I want to** know what type of mortgage document was uploaded\
**So that** I can validate it quickly.

**Acceptance Criteria:** - System classifies document into one of: -
Loan Estimate - Closing Disclosure - Flood Certificate - Credit Report -
Bank Statement - Classification is based on keyword/pattern matching. -
Document type is stored in database.

------------------------------------------------------------------------

### US-04: Detect Document Version

**As a** mortgage processor\
**I want to** identify the version of the document\
**So that** compliance checks can be validated.

**Acceptance Criteria:** - Version detection is based on keyword
logic. - Version is stored in database.

------------------------------------------------------------------------

## Epic 4: Indexing

### US-05: Count Pages

**As a** mortgage processor\
**I want to** know how many pages the document contains\
**So that** I can validate completeness.

**Acceptance Criteria:** - System counts total number of pages. - Page
count is stored in database. - Page count is visible in UI summary.

------------------------------------------------------------------------

## Epic 5: Field Extraction

### US-06: Extract Key Mortgage Fields

**As a** mortgage processor\
**I want to** extract important data fields\
**So that** I do not manually search the document.

**Acceptance Criteria:** - System extracts up to 15 predefined fields
depending on document type. - Extracted fields are stored as key-value
pairs. - Fields are displayed in structured format in UI.

------------------------------------------------------------------------

## Epic 6: Rule Validation

### US-07: Validate Basic Loan Rules

**As a** mortgage QC analyst\
**I want to** automatically validate predefined loan rules\
**So that** I can quickly identify compliance issues.

**Acceptance Criteria:** - Rules are defined in configuration (JSON). -
Example rules: - Credit Score ≥ 620 - APR ≤ 10% - Loan Amount exists -
Each rule displays Pass/Fail status. - Rule results are stored in
database.

------------------------------------------------------------------------

## Epic 7: Bank Statement Income Calculation

### US-08: Calculate Average Monthly Income

**As a** mortgage underwriter\
**I want to** calculate income from bank statement deposits\
**So that** I can assess borrower qualification.

**Acceptance Criteria:** - System detects deposit transactions. - System
calculates total deposits. - System calculates monthly average income. -
Results are displayed in UI.

------------------------------------------------------------------------

## Epic 8: Results & Export

### US-09: View Document Summary

**As a** mortgage processor\
**I want to** see document summary and extracted results\
**So that** I can review processing output.

**Acceptance Criteria:** - UI displays: - Document Type - Version - Page
Count - Extracted Fields - Rule Validation Results

------------------------------------------------------------------------

### US-10: Export Results to Excel

**As a** mortgage processor\
**I want to** download extracted results in Excel format\
**So that** I can share structured data externally.

**Acceptance Criteria:** - User can download .xlsx file. - File contains
extracted fields and rule results.

------------------------------------------------------------------------

### US-11: Export Results to Word

**As a** mortgage processor\
**I want to** download extracted results in Word format\
**So that** I can attach it to audit reports.

**Acceptance Criteria:** - User can download .docx file. - File contains
document summary and extracted data.

------------------------------------------------------------------------

# MVP Definition of Done

-   Single PDF upload works.
-   OCR executes automatically.
-   Document classified correctly (basic logic).
-   Up to 15 fields extracted.
-   Basic rule validation executed.
-   Income calculation works for bank statements.
-   Results displayed in UI.
-   Excel and Word export functional.

----------------------------------------------------------------------

Tech stack 

🧱 1️⃣ Frontend Stack (Desktop Application)
✅ Core

React 18

Electron 28+

TypeScript (strongly recommended)

Vite (faster than CRA)

🎨 UI Layer

TailwindCSS (fast styling)

ShadCN / Radix UI (optional clean components)

React Hook Form (for upload forms)

Axios (API calls)

🗂 State Management

MVP:

React Context

If scaling:

Zustand (lightweight)
OR

Redux Toolkit

📁 File Handling

Electron:

electron-store (for local config)

electron-builder (packaging Windows installer)

⚙ 2️⃣ Backend Stack (.NET 8)
✅ Core

.NET 8 Web API

ASP.NET Core

Minimal APIs OR Controllers (controllers recommended)

🧠 Processing Layer
OCR Integration

Tesseract CLI

System.Diagnostics.Process to call Tesseract

Ghostscript (if PDF → image conversion needed)

Optional improvement:

Tesseract .NET wrapper (Tesseract4Net)

📊 PDF Handling

iText7 (for page count & PDF reading)
OR

PdfSharpCore

🔍 Extraction Engine

Regex (System.Text.RegularExpressions)

Custom parsing services

Design it with interfaces:

public interface IClassificationEngine
public interface IExtractionEngine
public interface IRuleEngine

This ensures future upgrade flexibility.

📏 Rule Engine

JSON-based rule configuration

Newtonsoft.Json

Example rule config:

{
  "RuleName": "Minimum Credit Score",
  "Field": "CreditScore",
  "Operator": ">=",
  "Value": "620"
}
📦 Export Engine
Excel

ClosedXML

Word

OpenXML SDK

🗄 3️⃣ Database Stack
Database

SQL Server Express 2022 (local)

SSMS (management)

ORM

Entity Framework Core 8

Migration

EF Core Migrations

Core Tables (MVP)

Documents

ExtractedFields

RuleResults

ProcessingLogs

📂 4️⃣ File Storage Layer

Local Folder Structure:

/AppData/MortgAI/
    /Documents/
        /{DocumentId}/
            original.pdf
            ocr.txt
            extracted.json

Store only metadata in DB, not file blobs.

🧠 5️⃣ OCR Stack (Tesseract)
Required Components

Tesseract 5.x

English traineddata

Optional: Mortgage-specific traineddata later

Workflow

PDF → Image (if needed)

Image → Tesseract

Output → Text file

Save text in DB

🖥 6️⃣ Desktop Packaging

electron-builder

Windows MSI installer

Auto-start backend API when Electron launches

Architecture:

Electron App
    → Starts .NET API (localhost:5000)
    → React UI communicates via HTTP
🔐 7️⃣ Logging & Diagnostics

Serilog (structured logging)

Log to:

File

Console

Logs stored locally.

🧪 8️⃣ Testing Stack

Backend:

xUnit

FluentAssertions

Frontend:

Vitest

React Testing Library

📦 9️⃣ DevOps (Local Only)

Git

GitHub

GitHub Desktop

Manual build

No CI/CD required for MVP.

🧩 Complete Stack Summary
Frontend

React 18

Electron

TypeScript

TailwindCSS

Axios

Vite

Backend

.NET 8 Web API

EF Core 8

Serilog

Newtonsoft.Json

Database

SQL Server Express 2022

OCR

Tesseract 5.x

Ghostscript (optional)

Export

ClosedXML (Excel)

OpenXML SDK (Word)

Packaging

electron-builder

🏗 How Everything Connects
[Electron + React UI]
          ↓
  http://localhost:5000
          ↓
[.NET 8 Web API]
          ↓
 OCR Engine (Tesseract)
          ↓
 Classification Engine
          ↓
 Extraction Engine
          ↓
 Rule Engine
          ↓
 SQL Server Express
          ↓
 Export Engine (Excel/Word)

----------------------------------------------------------------------

Make sure the plan using best practices, design patterns, SOLID and DRY Principles as applicable. 
Make sure the plan uses existing logic as possible. 
Always use centralized logging framework with request tracing. 
Do not change the port numbers at any cost instead let the user know of any conflicts.
