---
name: banyan-member-feature
description: >
  Member/client-domain skill for implementing and maintaining member-related
  features in the BanyanFin ASP.NET Core MVC solution, including client listing,
  member identification, client details, addresses, status, verification,
  subscriptions, and member actions. Use together with the main Banyan skill;
  this file contains only member/client-specific guidance.
---

# BanyanFin Member / Client Feature Skill

## 1. Purpose and scope

Use this skill only for member/client-domain work in BanyanFin, such as:

- Member/client listing and search.
- Individual and institutional client information.
- Member numbers and introducer member numbers.
- Client details, addresses, and address management.
- Subscription type and effective date.
- Client status, status effective date, and verification.
- Existing member/client actions such as edit, details, address, add address, and deactivate.

This is a feature-domain supplement to the main Banyan development skill. Follow the main skill for the solution's general architecture, coding conventions, project layout, Bootstrap version, branding, security baseline, testing, and verification. Do not duplicate or replace those project-wide rules.

## 2. Inspect the existing member/client implementation first

Before changing code, inspect the existing solution and identify:

- The MVC application and relevant project references.
- `ClientController` and its existing actions.
- `UserSession` in `Banyan.Entities.ViewModel`.
- Existing authentication and session retrieval helpers.
- Existing client/member entities, result models, and view models.
- Existing client/member service and repository interfaces and implementations.
- Dependency injection registrations.
- Database access and stored-procedure execution conventions.
- Existing client/member list procedures and their actual definitions.
- Existing layouts, tables, filters, notifications, and page patterns.
- Existing routes/actions for client editing, details, addresses, adding addresses, and deactivation.

Reuse existing models, interfaces, services, repositories, helpers, routes, and UI components wherever possible. Extend existing implementations instead of creating duplicates. Do not refactor unrelated features.

## 3. Client retrieval and stored procedure rules

The member/client listing prompt identifies this SQL Server procedure:

- Database: `BanyanFin`
- Procedure: `[cl].[Client_Get]`

Its supplied contract is:

```sql
ALTER PROCEDURE [cl].[Client_Get]
    @Token VARBINARY(256),
    @SecretKey VARCHAR(100),
    @ID INT,
    @IsInstitute BIT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @UserID INT, @RoleID TINYINT;

    EXEC sec.ValidatePrivilege
        @Token,
        @SecretKey,
        @PrivilegeIDs = 2,
        @Select = 1,
        @UserID = @UserID OUTPUT,
        @RoleID = @RoleID OUTPUT;

    IF @IsInstitute IS NULL
        SELECT @IsInstitute = IsInstitute
        FROM cl.Client
        WHERE ID = @ID;

    IF @IsInstitute = 1
    BEGIN
        SELECT
            c.ID,
            c.ClientName,
            c.ClientNameBangla,
            c.MobileNo,
            c.EmailID,
            c.IsInstitute,
            c.SubscriptionTypeID,
            c.SubscriptionTypeEffectiveDate,
            c.MemberNo,
            c.IntroducerMemNo,
            c.ClientStatusID,
            c.ClientStatusEffectiveDate,
            c.IDIssueDate,
            IsVerified,
            ins.SignatoryName1,
            ins.SignatoryName2,
            ins.AddressID,
            ins.TradelicenseNo,
            ins.RegNo
        FROM cl.Client c
        LEFT JOIN cl.InstitutionDetails ins
            ON c.ID = ins.ClientID
            AND c.IsInstitute = 1;
    END
    ELSE
    BEGIN
        SELECT
            c.ID,
            c.ClientName,
            c.ClientNameBangla,
            c.ClientLastName,
            c.MobileNo,
            c.EmailID,
            c.IsInstitute,
            c.SubscriptionTypeID,
            c.SubscriptionTypeEffectiveDate,
            c.MemberNo,
            c.IntroducerMemNo,
            c.ClientStatusID,
            c.ClientStatusEffectiveDate,
            c.IDIssueDate,
            IsVerified,
            ind.FatherName,
            ind.FatherNameBang,
            ind.FatherClientNo,
            ind.MotherName,
            ind.MotherNameBang,
            ind.MotherClientNo,
            ind.SpouseName,
            ind.SpouseNameBang,
            ind.SpouseClientNo,
            ind.ProfessionID,
            ind.Gender,
            ind.Religion,
            ind.MaritalStatus,
            ind.BloodGroup,
            ind.DateOfBirth,
            ind.PresentAddressID,
            ind.PermanentAddressID,
            ind.EmployerName,
            ind.EmployerAddressID,
            ind.NID,
            ind.PassportNo,
            ind.TIN,
            ind.BirthPlaceDistrictID,
            ind.EducationalQualification,
            ind.BirthCertificateNo,
            ind.GuardianClientIDIfAssociate
        FROM cl.Client c
        LEFT JOIN cl.IndividualDetails ind
            ON c.ID = ind.ClientID
            AND c.IsInstitute = 0;
    END
END
```

Treat this as a supplied contract, not proof of the live database behavior. Inspect the actual database definition, parameter behavior, result shape, and existing callers before implementation.

### Important list-retrieval constraint

The supplied procedure accepts a specific `@ID`. Never assume that `@ID = 0` returns all members/clients. Determine how the application currently retrieves an authorized collection.

If `[cl].[Client_Get]` returns one client or otherwise cannot provide the required list:

1. Do not silently change its semantics.
2. Do not invent a new stored procedure or an unverified list query.
3. Inspect existing authorized list procedures and established data-access mechanisms.
4. Reuse an appropriate existing mechanism where available.
5. If no suitable mechanism exists, clearly identify the limitation and the smallest required database-side change.

Preserve the privilege validation performed by `sec.ValidatePrivilege`. Never let filtering, paging, or alternate retrieval bypass authorization.

## 4. Session and security values

Use the existing session-management pattern and `Banyan.Entities.ViewModel.UserSession`.

The supplied procedure parameters are associated with:

- `UserSession.Token`
- `UserSession.SecretKey`
- `UserSession.ID`

Before mapping them, inspect the session model and existing application conventions. In particular, establish whether `UserSession.ID` is the authenticated user ID or the requested client ID. Do not assume that a session user ID identifies every client in a listing.

Rules:

- Convert `Token` to `VARBINARY(256)` using the application's established token encoding convention. Do not choose an arbitrary encoding.
- Pass `SecretKey` securely as a parameter.
- Use the correct client ID for a single-client lookup; do not confuse it with the authenticated user's ID.
- Do not expose tokens or secret keys in browser output, URLs, logs, or error messages.
- Handle absent or expired sessions using the application's existing authentication behavior.
- Preserve `sec.ValidatePrivilege` and the application's authorization model.

## 5. Client result model

For the supplied `[cl].[Client_Get]` result, the requested model name is:

`Client_GetResult`

Follow the existing entity/model namespace and project conventions.

The model should:

- Represent only columns actually returned by the relevant database result.
- Support both individual and institutional result shapes.
- Include fields required by the member/client UI and existing actions.
- Use correct nullable C# types for nullable database columns.
- Map SQL types accurately, including `BIT`, `INT`, `VARCHAR`, `NVARCHAR`, `DATE`, and `DATETIME`.
- Avoid duplicate model definitions and invented columns.

Use a typed collection of `Client_GetResult` for list results, or the existing page-view-model pattern if the application uses one. If individual and institutional procedure branches return different columns, verify that the chosen mapping strategy handles both shapes safely; do not force incompatible result shapes into an unsuitable EF entity.

## 6. Service and repository responsibilities

Create or reuse the existing member/client service and repository types:

- `IClientService` / `ClientService`
- `IClientRepository` / `ClientRepository`

Extend existing interfaces and implementations where they already exist.

### Service

The client service should:

- Expose a meaningful asynchronous operation for retrieving member/client data.
- Accept the security/session values and appropriate filtering or pagination inputs required by the established design.
- Call the corresponding repository method.
- Return a typed collection or the solution's established result type.
- Keep SQL execution and database mapping out of the service and controller.
- Follow existing logging and exception-handling conventions.

### Repository

The repository should:

- Use the solution's established database context, connection factory, or data-access abstraction.
- Execute the verified stored procedure or existing authorized list mechanism.
- Pass parameters explicitly with correct SQL types and sizes:
  - `@Token`: `VARBINARY(256)`
  - `@SecretKey`: `VARCHAR(100)`
  - `@ID`: `INT`
  - `@IsInstitute`: nullable `BIT`, when applicable
- Map nullable fields and both individual/institutional result shapes correctly.
- Use parameterized execution; never concatenate values into SQL.
- Preserve the stored procedure's privilege validation.
- Follow existing async and cancellation-token conventions.

If EF Core's normal entity mapping is unsuitable for the procedure's differing result shapes, inspect and use the project's established raw SQL, ADO.NET, or stored-procedure mapping approach.

## 7. Client listing controller behavior

When implementing or updating `ClientController.Index`:

- Retrieve and validate the current `UserSession` using the existing helper.
- Resolve the correct token, secret key, and ID values.
- Call `IClientService` to obtain the authorized member/client data.
- Pass a typed collection or dedicated page view model to the view.
- Support a text-filter parameter and preserve its value after submission.
- Use the application's standard error and notification behavior.
- Keep the controller thin; do not put SQL, parameter handling, or result mapping in it.
- Preserve existing dashboard/layout conventions and avoid unrelated controller changes.

## 8. Member/client listing view

Create or update the `Index.cshtml` at the actual view path used by `ClientController`.

Use the main Banyan skill and the existing application pages as the authority for layout, Bootstrap, branding, shared components, and styling.

Use a responsive, accessible table. Select columns according to the actual available fields and existing UX conventions. Candidate columns include:

- Client ID
- Member Number
- Client Name
- Bangla Client Name, where appropriate
- Mobile Number
- Email
- Client Type (Individual / Institution)
- Subscription Type
- Client Status
- Verification Status
- Registration/ID Issue Date
- Row actions

Display dates readably and handle null values appropriately. Use Razor's normal HTML encoding. Never display security/session values. Provide a friendly empty state when no records match and follow existing loading, error, and notification patterns.

## 9. Member/client text filtering

Provide an accessible search/filter control above the listing, using the application's established interaction pattern.

Searchable fields may include the fields actually available in the result, such as:

- Client name and Bangla name
- Member number and introducer member number
- Mobile number
- Email
- Client ID

Filtering rules:

- Trim leading/trailing whitespace.
- Use case-insensitive matching where supported by the established conventions.
- Preserve the entered filter after submission.
- Provide a clear-filter action.
- Do not describe ordinary text matching as SQL Server full-text search unless full-text indexing is actually configured.

Choose the filtering location based on the verified data-access strategy:

- If the complete authorized result set is already available and reasonably small, an in-memory filter may be appropriate.
- For large datasets, prefer authorized server-side filtering and pagination.
- If SQL Server full-text search is configured and already used, follow that implementation.
- Do not load an entire large database table merely to filter it.
- Never weaken or bypass authorization to support search.

If the available single-client procedure cannot support listing/filtering, follow the list-retrieval constraint in Section 3.

## 10. Member/client row actions

Where the existing listing design requires a row-action dropdown, use the project's installed Bootstrap version and existing conventions.

The requested action order is:

1. Edit
2. Details
3. Address
4. AddAddress
5. Deactivate

Before creating links, inspect the existing controllers, action names, route templates, and parameter names. Use each selected client's actual ID. Reuse existing implementations and Razor tag helpers/URL-generation conventions. Do not invent routes or link to nonexistent actions. Ensure the dropdown is keyboard-accessible and has an accessible label.

Expected intent:

- **Edit:** open the existing edit page for the selected client.
- **Details:** open the existing client-details page.
- **Address:** open the existing address-list/management page.
- **AddAddress:** open the existing add-address page.
- **Deactivate:** invoke the existing deactivation workflow, respecting its HTTP method, authorization, antiforgery, confirmation, and notification patterns.

The supplied `MemberPrompt.txt` ends partway through the `AddAddress` description. It does not provide the remaining detailed action behavior. Inspect the actual application for these routes and workflows; do not infer missing route names, parameters, or implementation details from the incomplete prompt.

## 11. Completion checks for member/client work

In addition to the main Banyan skill's definition of done, verify the member/client-specific points:

- The live stored-procedure definition and result behavior were checked.
- A single-client procedure was not incorrectly treated as a list procedure.
- Session user ID and client ID were not conflated.
- Token encoding and SQL parameter types/sizes match established conventions.
- Privilege validation remains enforced.
- Individual and institutional result shapes are mapped safely.
- Search and pagination do not bypass authorization or load an unbounded dataset.
- Every row action points to an existing, verified route/workflow.
- No token, secret, or sensitive session value is rendered or logged.
- Relevant member/client tests were added or updated.
- Build and tests are reported accurately; never claim commands passed unless they were run.
