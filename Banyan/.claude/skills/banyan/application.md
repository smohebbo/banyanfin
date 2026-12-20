# BanyanFin -- Loan and Savings Application Module

## Software Requirement Specification (SRS)

**Project:** BanyanFin\
**Module:** Client Loan and Savings Application\
**Document Type:** Development Requirement and Implementation
Specification\
**Framework:** ASP.NET Core MVC / .NET 10\
**Architecture:** Layered Architecture (Entity, Repository, Service,
Web)

------------------------------------------------------------------------

# 1. Objective

Implement Loan Application and Savings Application functionality in the
existing BanyanFin project.

The functionality will allow users to initiate loan and savings
applications directly from the Client Index page.

The implementation must follow the existing BanyanFin architecture,
coding conventions, project guidelines, authentication mechanisms,
database access patterns, and UI design standards.

Reuse existing implementations wherever possible. Avoid creating
duplicate models, interfaces, services, repositories, or helper methods.

# 2. Read Project Guidelines First

Before making any changes, read and strictly follow the project
development guidelines:

`D:\Development\C sharp\Mothbari\BanyanFin\source\banyanFinGitLatest\banyanfin\Banyan\.claude\skills\banyan\SKILL.md`

Inspect the existing solution to identify:

1.  MVC application and project references.
2.  Existing `ClientController` and its actions.
3.  `UserSession` in `Banyan.Entities.ViewModel`.
4.  Existing authentication and session retrieval helpers.
5.  Existing client-related models and view models.
6.  Existing service and repository class libraries.
7.  Existing service and repository interfaces.
8.  Dependency injection registrations.
9.  Database access and stored procedure execution conventions.
10. Existing layouts, Bootstrap components, tables, filters, and alert
    notifications.
11. Existing routes and implementations for client editing, details,
    addresses, and deactivation.
12. Existing SQL Server table-valued parameter (TVP) implementations.

**Important:** Follow the existing project structure instead of
introducing a new architectural pattern.

# 3. Client Index Page Changes

Modify the existing Client Index page.

Add two new action items to the existing client action dropdown menu:

1.  Apply Loan Application
2.  Apply Saving Application

### Expected behavior

**Apply Loan Application** - Navigate to the Loan Application GET action
in the new ApplicationController. - Load the Loan Application form. -
Display relevant client information using the existing client context
and session-management conventions.

**Apply Saving Application** - Navigate to the Savings Application GET
action in the new ApplicationController. - Load the Savings Application
form. - Display relevant client information using the existing client
context and session-management conventions.

Maintain the existing dropdown design, Bootstrap styling, icons,
permissions, and menu behavior. Do not modify or break existing client
dropdown actions.

# 4. ApplicationController

Create a new MVC controller named `ApplicationController` in the
existing Web project's controller directory.

Implement the following four actions.

## 4.1 LoanApplication -- GET

  Property      Requirement
  ------------- -------------------------------
  Action Name   LoanApplication
  HTTP Method   GET
  Parameter     Empty
  Model         `In.Applications`
  Purpose       Display Loan Application form

Expected implementation: - Retrieve the authenticated user's session
using the existing session-management pattern. - Initialize the
`In.Applications` model. - Populate relevant client information using
the existing application context. - Load required dropdown data,
including loan products and application purposes, using existing
services. - Return the Loan Application view.

## 4.2 SavingsApplication -- GET

  Property      Requirement
  ------------- ----------------------------------
  Action Name   SavingsApplication
  HTTP Method   GET
  Parameter     Empty
  Model         `Sav.SavingsAccount`
  Purpose       Display Savings Application form

Expected implementation: - Retrieve the authenticated user's session. -
Initialize the `Sav.SavingsAccount` model. - Populate relevant client
information using the existing application context. - Load available
savings products using existing services. - Return the Savings
Application view.

## 4.3 LoanApplication -- POST

  Property      Requirement
  ------------- -------------------------
  Action Name   LoanApplication
  HTTP Method   POST
  Parameter     `In.Applications`
  Model         `In.Applications`
  Purpose       Submit Loan Application

Expected implementation: 1. Receive the Loan Application form data. 2.
Validate the submitted model. 3. Verify the authenticated session. 4.
Pass the application data to the service layer. 5. Execute
`[ln].[Application_Create]` through the repository layer. 6. Retrieve
the newly generated application ID. 7. Display the existing success
notification. 8. Redirect according to the existing application
workflow.

If validation or database execution fails, display an appropriate error
notification and preserve submitted form data where appropriate.

## 4.4 SavingsApplication -- POST

  Property      Requirement
  ------------- ----------------------------
  Action Name   SavingsApplication
  HTTP Method   POST
  Parameter     `Sav.SavingsAccount`
  Model         `Sav.SavingsAccount`
  Purpose       Submit Savings Application

Expected implementation: 1. Receive the Savings Application form data.
2. Validate the submitted model. 3. Verify the authenticated session. 4.
Pass the application data to the service layer. 5. Execute
`[sav].[SavingsApplication_Create]` through the repository layer. 6.
Retrieve the newly generated application ID. 7. Display the existing
success notification. 8. Redirect according to the existing application
workflow.

Handle validation and database errors using existing BanyanFin
conventions.

# 5. Database Requirements

## 5.1 Loan Application Table

Existing database table: `[ln].[Applications]`

  Column                              SQL Data Type       Nullable
  ----------------------------------- ------------------- ----------
  ID                                  int IDENTITY(1,1)   No
  ClientID                            int                 No
  LoanProductID                       smallint            No
  ApplicationDate                     date                No
  PurposeID                           tinyint             No
  PurposeIfOther                      varchar(50)         Yes
  TotalMonthlyIncomeShown             decimal(12,0)       No
  TotalMonthlyExpenditureShown        decimal(12,0)       No
  OtherInstitutionLoanAmount          decimal(12,0)       Yes
  OtherInstitutionInstallmentAmount   decimal(12,0)       Yes
  TotalGuarantorAmount                decimal(12,0)       Yes
  TotalFDRAmount                      decimal(12,0)       Yes
  MortgageAmount                      decimal(18,0)       Yes
  StatusID                            tinyint             No
  StatusChangedBy                     smallint            No
  StatusNote                          nvarchar(200)       Yes
  StatusDate                          date                No
  RequestedAmount                     decimal(12,0)       No
  NoOfInstallment                     tinyint             No
  InstallmentAmount                   decimal(12,0)       No
  FirstInstallmentYM                  date                No
  SanctionedAmount                    decimal(12,0)       Yes
  UserID                              smallint            No
  SetDate                             datetime            No

## 5.2 Loan Application Stored Procedure

Use the existing stored procedure: `[ln].[Application_Create]`

Parameters:

  Parameter      Type              Direction
  -------------- ----------------- -----------------
  @Token         varbinary(256)    Input
  @SecretKey     varchar(100)      Input
  @Application   ln.Applications   Input, READONLY
  @ID            int               Output

Stored procedure responsibilities: - Validate the user's privilege using
`sec.ValidatePrivilege`. - Use privilege ID `9`. - Perform insert
authorization using `@Insert=1`. - Obtain the authenticated UserID from
privilege validation. - Set the application creation timestamp using
`GETDATE()`. - Insert the submitted application data. - Return the
generated application ID through `@ID`. - Log database errors in
`core.EventLog`. - Rethrow SQL exceptions.

Do not bypass or duplicate the stored procedure's privilege validation.

## 5.3 Savings Application Table

The supplied existing table is `[sav].[SavingsAccounts]`:

  Column             SQL Data Type   Nullable
  ------------------ --------------- ----------
  ClientAccountID    int             No
  SavingsProductID   smallint        Yes
  Balance            decimal(12,2)   Yes
  BlockAmount        decimal(12,2)   Yes
  BlockStartsFrom    date            Yes
  BlockExpiresOn     date            Yes

**Important:** The supplied creation procedure inserts into
`[sav].[SavingsApplication]`, not `[sav].[SavingsAccounts]`.

The application model and repository must follow the actual application
transaction structure rather than treating an application submission as
an already-created savings account.

## 5.4 Savings Application Stored Procedure

Use the existing stored procedure: `[sav].[SavingsApplication_Create]`

Parameters:

  Parameter             Type                     Direction
  --------------------- ------------------------ -----------------
  @Token                varbinary(256)           Input
  @SecretKey            varchar(100)             Input
  @SavingsApplication   sav.SavingsApplication   Input, READONLY
  @ID                   int                      Output

Stored procedure responsibilities: - Validate privilege through
`sec.ValidatePrivilege`. - Use privilege ID `10`. - Perform insert
authorization using `@Insert=1`. - Obtain the authenticated UserID from
privilege validation. - Set the creation timestamp using `GETDATE()`. -
Insert the submitted savings application. - Return the generated ID
through `@ID`. - Log SQL exceptions in `core.EventLog`. - Rethrow SQL
exceptions.

# 6. Model Requirements

Reuse existing models if they are already available.

Required model references:

**Loan Application:** `In.Applications`\
**Savings Application:** `Sav.SavingsAccount`

Inspect the existing Entity project before creating or modifying models.

The model properties must correspond to the database columns and stored
procedure table-valued parameter definitions. Ensure correct SQL data
type mappings, nullability, validation attributes, and property naming
conventions.

For loan applications, support all required application fields: -
ClientID - LoanProductID - ApplicationDate - PurposeID -
PurposeIfOther - TotalMonthlyIncomeShown -
TotalMonthlyExpenditureShown - OtherInstitutionLoanAmount -
OtherInstitutionInstallmentAmount - TotalGuarantorAmount -
TotalFDRAmount - MortgageAmount - RequestedAmount - NoOfInstallment -
InstallmentAmount - FirstInstallmentYM

For savings applications, support the fields defined by the actual
`sav.SavingsApplication` table-valued parameter.

Do not assume that the provided `SavingsAccounts` table is the TVP
definition.

# 7. Authentication and Session Management

Use the existing authenticated session implementation and retrieve
`Banyan.Entities.ViewModel.UserSession`.

Required values:

  Property                Purpose
  ----------------------- -------------------------------
  UserSession.Token       Authentication token
  UserSession.SecretKey   Authentication secret
  UserSession.ID          Authenticated user/session ID

Requirements: 1. Retrieve the session using existing authentication
helpers. 2. Convert Token to `VARBINARY(256)` using the existing token
encoding convention. 3. Do not introduce a different token encoding
method. 4. Pass SecretKey securely as a parameter. 5. Inspect the
meaning of `UserSession.ID` before mapping it to the stored procedure's
`@ID`. 6. Do not assume the authenticated user's ID is the selected
client's ID. 7. Obtain ClientID from the appropriate existing client
context. 8. Never expose Token or SecretKey in the browser, URL, logs,
or error messages. 9. Handle missing or expired sessions using existing
authentication behavior. 10. Preserve privilege validation performed by
`sec.ValidatePrivilege`.

# 8. Service Layer Requirements

Create or extend the existing Application Service implementation,
following existing service naming conventions.

### Loan Application

-   Accept `In.Applications`.
-   Receive required session authentication values through the
    established architecture.
-   Validate application data.
-   Call the loan application repository.
-   Return the generated application ID or the existing project-standard
    result type.

### Savings Application

-   Accept `Sav.SavingsAccount`.
-   Receive required session authentication values.
-   Validate application data.
-   Call the savings application repository.
-   Return the generated application ID or the existing project-standard
    result type.

Create service interfaces only if equivalent interfaces do not already
exist.

# 9. Repository Layer Requirements

Create or extend the existing Application Repository.

### Loan Application Repository

Execute `[ln].[Application_Create]`: - Pass the token. - Pass the secret
key. - Construct the correct `ln.Applications` table-valued parameter. -
Pass the TVP using the existing database access convention. - Define and
retrieve output parameter `@ID`. - Return the generated ID.

### Savings Application Repository

Execute `[sav].[SavingsApplication_Create]`: - Pass the token. - Pass
the secret key. - Construct the correct `sav.SavingsApplication`
table-valued parameter. - Pass the TVP using the existing database
access convention. - Define and retrieve output parameter `@ID`. -
Return the generated ID.

Important: - Inspect existing repository implementations for TVP
handling. - Reuse the existing SQL connection and command execution
infrastructure. - Follow existing transaction and exception-handling
conventions. - Do not introduce unnecessary database dependencies.

# 10. Dependency Injection (IoC)

Register the required service and repository implementations in the
existing dependency injection configuration.

Requirements: 1. Register the application service interface and
implementation. 2. Register the application repository interface and
implementation. 3. Follow existing project lifetime conventions (Scoped,
Transient, or Singleton). 4. Avoid duplicate registrations. 5. Ensure
the MVC controller receives dependencies through constructor injection.
6. Verify that the application starts successfully without DI resolution
errors.

# 11. View Requirements

Create the necessary Razor views under the existing Web project's
application controller view directory:

`Views/Application/`

Required views: 1. `LoanApplication.cshtml` 2.
`SavingsApplication.cshtml`

## 11.1 LoanApplication.cshtml

Create a user-friendly Loan Application form supporting: - Client
information - Loan product selection - Application date - Application
purpose - Purpose description when Other is selected - Total monthly
income - Total monthly expenditure - Other institution loan amount -
Other institution installment amount - Total guarantor amount - Total
FDR amount - Mortgage amount - Requested loan amount - Number of
installments - Installment amount - First installment year/month

Requirements: - Use existing Bootstrap 5 styling. - Reuse existing
dropdown-loading patterns. - Use appropriate form controls. - Apply
client-side and server-side validation. - Display validation messages
using existing project conventions. - Use antiforgery protection. - Use
existing success and error notification components. - Follow existing
page layout and responsive design.

## 11.2 SavingsApplication.cshtml

Create a user-friendly Savings Application form supporting: - Client
information - Savings product selection - Application date - Application
amount

Requirements: - Use Bootstrap 5. - Follow the existing BanyanFin form
design. - Apply validation. - Use existing dropdown and notification
conventions. - Include antiforgery protection. - Ensure the form is
responsive.

# 12. Client Context and Data Integrity

Both application types must be associated with the correct client.

The client selected from the Client Index page must be identified using
the existing application context.

The GET actions must have no explicit action parameters as specified.
Inspect the existing application to determine how the selected client is
retained between the Client Index page and the ApplicationController.

If the existing architecture does not provide a secure selected-client
context, identify this as an implementation dependency rather than
silently mapping `UserSession.ID` to `ClientID`.

For POST operations: - Never trust a client ID solely because it was
submitted from a hidden form field. - Verify the client context using
existing authorization and business rules. - Ensure the application is
associated with the intended client. - Prevent unauthorized applications
for another client.

# 13. UI and User Experience

Follow existing BanyanFin branding and design guidelines.

  Color       Hex Code   Usage
  ----------- ---------- ---------------------------------
  Deep Navy   #123B5D    Primary headings and navigation
  Teal        #168F8B    Secondary actions
  Green       #2E9B62    Success messages
  Amber       #E5A72F    Warnings
  Red         #D9534F    Errors

Additional requirements: - Bootstrap 5. - Consistent spacing and
typography. - Responsive forms. - Existing notification mechanism. -
Consistent buttons and dropdown menus. - Avoid unnecessary JavaScript
libraries. - Reuse existing CSS and JavaScript wherever possible.

# 14. Security and Validation

Implement the following security requirements: 1. Require authenticated
access to all application actions. 2. Preserve existing privilege
validation. 3. Use server-side model validation. 4. Apply antiforgery
validation to POST actions. 5. Do not expose authentication credentials.
6. Validate the selected client against existing business authorization
rules. 7. Validate numeric and monetary values. 8. Validate required
product selections. 9. Handle invalid or expired sessions. 10. Handle
SQL exceptions using existing application error-handling conventions.
11. Prevent duplicate submissions where the existing architecture
supports this. 12. Do not allow browser-submitted UserID,
StatusChangedBy, or other system-controlled values to override trusted
database-generated values.

# 15. Implementation Sequence

Follow this sequence to minimize unnecessary changes:

1.  Read `SKILL.md`.
2.  Inspect the existing solution and project dependencies.
3.  Inspect ClientController and Client Index dropdown implementation.
4.  Inspect UserSession and authentication helpers.
5.  Inspect existing loan and savings application models.
6.  Inspect existing repository and service implementations.
7.  Inspect the two stored procedures and their TVP definitions.
8.  Implement or extend the required models.
9.  Implement repository interfaces and classes.
10. Implement service interfaces and classes.
11. Register dependencies through IoC.
12. Create ApplicationController with GET and POST actions.
13. Create LoanApplication.cshtml.
14. Create SavingsApplication.cshtml.
15. Update the Client Index dropdown.
16. Build the complete solution.
17. Fix compilation and dependency injection errors.
18. Test both application workflows.
19. Verify database insertions and generated application IDs.

# 16. Acceptance Criteria

## Client Index

-   [ ] Apply Loan Application appears in the client action dropdown.
-   [ ] Apply Saving Application appears in the client action dropdown.
-   [ ] Both actions navigate to the correct GET actions.
-   [ ] Existing client actions continue working.

## Loan Application

-   [ ] LoanApplication GET loads successfully.
-   [ ] Loan application form displays correctly.
-   [ ] Required dropdowns load correctly.
-   [ ] LoanApplication POST validates submitted information.
-   [ ] `[ln].[Application_Create]` executes successfully.
-   [ ] Correct ClientID is saved.
-   [ ] Correct authenticated UserID is recorded by the procedure.
-   [ ] Generated application ID is retrieved.
-   [ ] Success and error notifications work correctly.

## Savings Application

-   [ ] SavingsApplication GET loads successfully.
-   [ ] Savings application form displays correctly.
-   [ ] Savings product dropdown loads correctly.
-   [ ] SavingsApplication POST validates submitted information.
-   [ ] `[sav].[SavingsApplication_Create]` executes successfully.
-   [ ] Correct ClientID is saved.
-   [ ] Correct authenticated UserID is recorded by the procedure.
-   [ ] Generated application ID is retrieved.
-   [ ] Success and error notifications work correctly.

## Architecture

-   [ ] Existing layered architecture is maintained.
-   [ ] Existing models are reused wherever possible.
-   [ ] Repository and service interfaces follow existing conventions.
-   [ ] IoC registrations are correct.
-   [ ] Stored procedures are executed through the repository layer.
-   [ ] TVPs use the correct SQL table types and column ordering.
-   [ ] Authentication and privilege validation are preserved.
-   [ ] No credentials are exposed.
-   [ ] Complete solution builds successfully.
-   [ ] No existing functionality is broken.

# 17. Final Development Instructions

Implement the complete functionality within the existing BanyanFin
solution.

**Strict development rules:** 1. Do not create a separate project or
change the existing architecture. 2. Do not duplicate existing models,
services, repositories, or interfaces. 3. Do not modify stored
procedures unless explicitly required and approved. 4. Do not assume
database TVP structures without inspecting their actual definitions. 5.
Do not hardcode authenticated user IDs or client IDs. 6. Do not bypass
`sec.ValidatePrivilege`. 7. Reuse the existing token encoding and
database execution mechanisms. 8. Maintain the existing BanyanFin UI and
coding standards. 9. Avoid unrelated refactoring. 10. Build and verify
the complete solution after implementation.

**Final response required from the coding agent:**

Provide an implementation summary containing: - Files created. - Files
modified. - Controller actions implemented. - Service and repository
methods implemented. - IoC registrations added or reused. - Stored
procedures integrated. - Build results. - Any unresolved database schema
or implementation dependencies.

Do not report successful implementation of any component that has not
actually been implemented and verified.
