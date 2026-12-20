---
name: banyan-address-management
description: AddressBook-specific development skill for BanyanFin. Use with the main Banyan skill; consult the member skill only for client-list integration.
---

# BanyanFin Address Management Skill

## 1. Scope and skill boundaries

This file covers AddressBook model mapping, stored procedures, Address service/repository, AddressController, Address views, and Address-specific client-list links.

Use `skill-banyan_v1.md` for general architecture, naming, project layout, dependency injection, Bootstrap, branding, security, testing, and verification. Use `memeberSkill.md` for member/client behavior. Do not duplicate or replace those skills.

Inspect existing code before changes. Reuse existing models, interfaces, services, repositories, routes, lookup sources, and UI components.

## 2. Inspect first

Identify the MVC project; existing AddressController; Address model/view models; service/repository interfaces and implementations; DI registrations; stored-procedure and table-valued-parameter patterns; actual SQL type `ad.AddressBook`; actual procedure definitions; geographic lookup sources; client/address relationship; routes; views; layouts; Bootstrap components; search and notification patterns.

The local solution and live database take precedence over assumptions in this document.

## 3. Supplied AddressBook table contract

Database: `BanyanFin`

```sql
CREATE TABLE [ad].[AddressBook]
(
    [ID] [int] IDENTITY(1,1) NOT NULL,
    [AddressLine1] [nvarchar](100) NOT NULL,
    [AddressLine2] [nvarchar](100) NULL,
    [AddressLine1Bangla] [nvarchar](100) NULL,
    [DistrictID] [int] NULL,
    [UpazilaID] [int] NULL,
    [UnionID] [int] NULL,
    [VillageID] [int] NULL,
    [PostOffice] [varchar](50) NULL,
    [TelephoneNo] [varchar](15) NULL,
    [MobileNo] [varchar](15) NULL,
    [Email] [varchar](30) NULL,
    CONSTRAINT [PK_Address] PRIMARY KEY CLUSTERED ([ID] ASC)
);
GO
ALTER TABLE [ad].[AddressBook] WITH CHECK ADD CONSTRAINT [FK_AddressBook_Union]
FOREIGN KEY([UnionID]) REFERENCES [ad].[Union] ([ID]);
GO
ALTER TABLE [ad].[AddressBook] CHECK CONSTRAINT [FK_AddressBook_Union];
GO
```

The supplied script also includes extended property `ID last real value` = `9214`; treat it as metadata, not an instruction to reseed identity values.

Create/reuse the `Address` model in the existing `Banyan.Entities` conventions. Map only these columns:

| Column | SQL type | C# type |
|---|---|---|
| ID | int identity, not null | int |
| AddressLine1 | nvarchar(100), not null | string |
| AddressLine2 | nvarchar(100), null | string? |
| AddressLine1Bangla | nvarchar(100), null | string? |
| DistrictID | int, null | int? |
| UpazilaID | int, null | int? |
| UnionID | int, null | int? |
| VillageID | int, null | int? |
| PostOffice | varchar(50), null | string? |
| TelephoneNo | varchar(15), null | string? |
| MobileNo | varchar(15), null | string? |
| Email | varchar(30), null | string? |

The supplied schema shows only the `UnionID` foreign key. Do not invent other foreign keys or add `ClientID` unless the actual schema proves it exists.

## 4. Supplied stored procedures

### Create: `ad.AddressBook_Create`

```sql
ALTER PROCEDURE [ad].[AddressBook_Create]
    @AddressBook AS ad.AddressBook READONLY,
    @ID int OUTPUT
AS
BEGIN
    INSERT INTO ad.AddressBook
    (
        AddressLine1, AddressLine2, AddressLine1Bangla,
        DistrictID, UpazilaID, UnionID, VillageID,
        PostOffice, TelephoneNo, MobileNo, Email
    )
    SELECT
        AddressLine1, AddressLine2, AddressLine1Bangla,
        DistrictID, UpazilaID, UnionID, VillageID,
        PostOffice, TelephoneNo, MobileNo, Email
    FROM @AddressBook;

    SET @ID = SCOPE_IDENTITY();
    EXEC ad.AddressBook_Get @ID;
END
```

Inspect the actual user-defined table type `ad.AddressBook` before creating a TVP. Its definition was not supplied. Match its column names, order, SQL types, lengths, and nullability exactly. Pass `@ID` as an output parameter with the correct SQL type/direction. Handle the returned `AddressBook_Get` result using existing mapping conventions.

### Update: `ad.AddressBook_Update`

```sql
ALTER PROCEDURE [ad].[AddressBook_Update]
    @AddressBook AS ad.AddressBook READONLY
AS
BEGIN
    UPDATE a SET
        a.AddressLine1 = COALESCE(x.AddressLine1, a.AddressLine1),
        a.AddressLine2 = COALESCE(x.AddressLine2, a.AddressLine2),
        a.AddressLine1Bangla = COALESCE(x.AddressLine1Bangla, a.AddressLine1Bangla),
        a.DistrictID = COALESCE(x.DistrictID, a.DistrictID),
        a.UpazilaID = COALESCE(x.UpazilaID, a.UpazilaID),
        a.UnionID = COALESCE(x.UnionID, a.UnionID),
        a.VillageID = COALESCE(x.VillageID, a.VillageID),
        a.PostOffice = COALESCE(x.PostOffice, a.PostOffice),
        a.TelephoneNo = COALESCE(x.TelephoneNo, a.TelephoneNo),
        a.MobileNo = COALESCE(x.MobileNo, a.MobileNo),
        a.Email = COALESCE(x.Email, a.Email)
    FROM ad.AddressBook a
    INNER JOIN @AddressBook x ON a.ID = x.ID
      AND (
        (x.AddressLine1 IS NOT NULL AND x.AddressLine1 <> COALESCE(a.AddressLine1, '')) OR
        (x.AddressLine2 IS NOT NULL AND x.AddressLine2 <> COALESCE(a.AddressLine2, '')) OR
        (x.AddressLine1Bangla IS NOT NULL AND x.AddressLine1Bangla <> COALESCE(a.AddressLine1Bangla, '')) OR
        (x.DistrictID IS NOT NULL AND x.DistrictID <> COALESCE(a.DistrictID, '')) OR
        (x.UpazilaID IS NOT NULL AND x.UpazilaID <> COALESCE(a.UpazilaID, '')) OR
        (x.UnionID IS NOT NULL AND x.UnionID <> COALESCE(a.UnionID, '')) OR
        (x.VillageID IS NOT NULL AND x.VillageID <> COALESCE(a.VillageID, '')) OR
        (x.PostOffice IS NOT NULL AND x.PostOffice <> COALESCE(a.PostOffice, '')) OR
        (x.TelephoneNo IS NOT NULL AND x.TelephoneNo <> COALESCE(a.TelephoneNo, '')) OR
        (x.MobileNo IS NOT NULL AND x.MobileNo <> COALESCE(a.MobileNo, '')) OR
        (x.Email IS NOT NULL AND x.Email <> COALESCE(a.Email, ''))
      );

    DECLARE @ID int;
    SELECT @ID = ID FROM @AddressBook;
    EXEC ad.AddressBook_Get @ID;
END
```

Verify the live procedure. Because it uses `COALESCE`, a NULL input may mean “preserve the current value,” not “clear this nullable field.” The integer comparisons use `COALESCE(integer_column, '')`; verify this against the live database. The procedure assigns one ID from the TVP, so verify whether exactly one row is expected. Do not silently alter the procedure or claim nullable values can be cleared unless supported.

### Get: `ad.AddressBook_Get`

```sql
ALTER PROCEDURE [ad].[AddressBook_Get] @ID int
AS
BEGIN
    SELECT
        ID, AddressLine1, AddressLine2, AddressLine1Bangla,
        DistrictID, UpazilaID, UnionID, VillageID,
        PostOffice, TelephoneNo, MobileNo, Email
    FROM ad.AddressBook
    WHERE ID = @ID;
END
```

This is a single-record lookup, not a list procedure.

**Critical mismatch:** `GetAllAddress` and the Address Index page require a collection, but this procedure accepts one ID and filters by it. Do not assume `0`, NULL, or another value returns all records. Inspect for an existing list procedure or approved list query. If none exists, report that a list-capable database mechanism is required. Do not invent a procedure or silently change `AddressBook_Get`.

## 5. Service

Create/reuse `AddressService` and its interface in the existing service layer. Required logical operations:

- `GetAllAddress` — no parameter.
- `AddNewAddress(p_address)` — Address model parameter named `p_address`.
- `UpdateAddress(p_address)` — Address model parameter named `p_address`.
- `DeleteAddress(p_addressId)` — Address ID parameter named `p_addressId`.

Follow existing async naming and return conventions (for example, `GetAllAddressAsync`). Validate input using existing conventions, call the repository, and keep SQL/TVP logic out of the service. Propagate cancellation tokens where supported. Do not duplicate existing interfaces or implementations.

## 6. Repository

Create/reuse `AddressRepository` and its interface in the existing repository layer. Required logical operations:

- `AddAddress(p_address)` — execute `ad.AddressBook_Create`.
- `EditAddress(p_address)` — execute `ad.AddressBook_Update`.
- `getallAddress()` — use a verified list-capable database mechanism.
- Delete by Address ID — only use an existing verified delete procedure/mechanism.
- Get by Address ID — use `ad.AddressBook_Get` where needed.

Use the existing database context/connection and stored-procedure conventions. Use parameterized execution, exact SQL types/sizes/directions, and the verified TVP schema. Map results to the Address model or established DTO. Use async I/O where supported.

No delete procedure was supplied. Inspect the database and current code; do not invent a procedure name or unsafe delete SQL. If no approved delete mechanism exists, report the blocker.

## 7. AddressController

Create/reuse `AddressController` in the actual MVC project.

Required workflows:
- `Index`: return the Address list.
- Add GET/POST actions for `AddNewAddress`.
- Edit GET/POST actions for `EditAddress`.
- POST create accepts the Address model using the `Banyan.Entities` convention.
- After successful insertion, redirect to the Address list.
- Implement delete only if a verified authorized database delete mechanism exists.

Inspect existing route/action naming before selecting signatures. Use model validation, antiforgery protection, authorization, existing session behavior, and standard error/notification handling. The controller calls `IAddressService`; it must not execute SQL or construct TVPs.

The supplied Address procedures do not show Token or SecretKey parameters. Inspect actual definitions/callers before deciding whether session values are needed. Do not pass invented parameters. Keep any required secrets server-side.

## 8. Views and workflow

Create/update Index, Add, and Edit views at the actual MVC view path. Follow existing layout, Bootstrap version, BanyanFin branding, shared components, validation, and notification patterns.

Address Index:
- Responsive table and friendly empty state.
- Search/filter control following the client-list pattern.
- A **+ Add new address** button beside the search button, linking to the verified `AddNewAddress` action.
- An Edit action per row linking to verified `EditAddress`, passing the actual AddressBook ID.
- Delete action only when a verified authorized delete workflow exists.
- Show geographic names only when actual lookup data is available; otherwise follow the existing ID display convention.

Add:
- Inputs for actual AddressBook fields.
- `AddressLine1` required, max 100.
- Respect optional fields and SQL lengths.
- Use existing District/Upazila/Union/Village lookup sources; do not invent endpoints or static lookup values.
- On successful create, redirect to Index.

Edit:
- Load by actual AddressBook ID.
- Handle missing record with standard not-found behavior.
- Populate the form from the retrieved record.
- Respect actual update semantics for NULL/unchanged values.
- On success, follow existing convention; if none exists, redirect to Index with a success notification.

## 9. Client-list integration

The member/client list has Address and AddAddress row actions. Integrate only after verifying routes and the relationship:

- **AddAddress** links to the verified Address add workflow. Pass Client.ID only if the actual route and data relationship require it.
- **Address** links to an existing client-specific address page only if supported.
- Address list **Edit** uses AddressBook.ID, never Client.ID.
- Address list **+ Add new address** links to the verified Address add route.
- The supplied AddressBook table has no ClientID. Inspect client detail columns or a linking table. Do not invent a foreign key, linking table, route, or persistence behavior.

Keep member-side navigation guidance in `memeberSkill.md`; keep Address CRUD details here.

## 10. Validation and data integrity

Align server-side validation with the schema:
- AddressLine1: required, max 100 Unicode characters.
- AddressLine2: optional, max 100.
- AddressLine1Bangla: optional, max 100.
- PostOffice: optional, max 50.
- TelephoneNo: optional, max 15.
- MobileNo: optional, max 15.
- Email: optional, max 30.
- DistrictID, UpazilaID, UnionID, VillageID: nullable integers; validate against actual lookup data where available.

Always validate on the server.

## 11. Workflow and definition of done

1. Read the main Banyan skill and inspect the solution.
2. Inspect Address model, existing Address code, DI, routes, and UI.
3. Inspect the live table type and stored procedures.
4. Resolve the all-addresses/list retrieval mismatch.
5. Resolve the missing delete mechanism if delete is required.
6. Verify client/address relationship before wiring client-specific links.
7. Implement/reuse model, repository, service, DI, controller, and views in correct layers.
8. Add/update tests for create, update, get, list, validation, missing records, authorization, and delete if supported.
9. Run relevant build and test commands.
10. Report database-side blockers explicitly.

Done means the model maps the real schema; TVP is verified; create handles output ID/result; update respects actual NULL semantics; single-record Get is not misused for listing; list and delete use verified mechanisms; DI/service/repository/controller/views follow local conventions; search/Add/Edit links work with correct IDs; client links use verified routes/relationships; secrets are not exposed; tests/build results are reported truthfully.

## 12. Unspecified items to verify

The requirements omit: the TVP type definition; a list-capable procedure; a delete procedure/mechanism; explicit ClientID or other client/address relationship; exact MVC route/action signatures and view names; definitive nullable-field clearing behavior; and exact service return/notification conventions. Do not guess. Reuse verified implementations or report the smallest required database/application change.
