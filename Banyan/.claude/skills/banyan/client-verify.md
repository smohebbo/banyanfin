# Client Verification Development Skill

## 1. Skill Overview

Skill Name `banyan-client-verify`  
Project BanyanFin  
Feature Client Verification  
Architecture Layered Architecture (MVC, Service, Repository)  
Framework .NET 10  
Database SQL Server  

This skill defines the development standards and implementation instructions for the Client Verification functionality in the BanyanFin application.

Follow this skill whenever implementing, modifying, debugging, or extending the Client Verification feature.

---

## 2. Mandatory Project Guidelines

Before starting any development, read and follow the main BanyanFin development guideline

`DDevelopmentC sharpMothbariBanyanFinsourcebanyanFinGitLatestbanyanfinBanyan.claudeskillsbanyanskill-banyan_v1.md`

The main project guideline takes precedence over this feature-specific skill.

Inspect the existing solution before making changes.

Identify

- MVC application and project references.
- Existing `ClientController` and its actions.
- `UserSession` in `Banyan.Entities.ViewModel`.
- Authentication and session retrieval helpers.
- Existing client models and view models.
- Client service and repository implementations.
- Existing service and repository interfaces.
- Dependency injection registrations.
- Database connection and stored procedure execution conventions.
- Existing Bootstrap components and notification mechanisms.
- Existing client editing, details, address, and deactivation implementations.

### Development Principles

1. Reuse existing implementations whenever possible.
2. Do not create duplicate models, interfaces, services, or repositories.
3. Follow the existing layered architecture.
4. Do not introduce unnecessary dependencies.
5. Do not modify unrelated functionality.
6. Follow existing naming conventions and coding standards.
7. Keep controller, service, and repository responsibilities separate.

---

## 3. Feature Requirements

Implement Client Verification using the existing Client Index page.

The feature must provide the following functionality

- Display a new action named `Verified` in the client action dropdown.
- Enable the action for unverified clients.
- Disable the action when the client is already verified.
- Execute the verification through the existing Client Service and Client Repository.
- Execute the stored procedure `[cl].[Client_Verify]`.
- Display a Bootstrap success alert after successful verification.
- Preserve existing authentication and privilege validation.

### Client Verification Status

Use the existing database column

`cl.Client.IsVerified`

 IsVerified  UI Behavior 
------
 0 or not verified  Verified action enabled 
 1  Verified action disabled 

Do not introduce a new verification status field.

---

## 4. MVC Controller Implementation

Modify the existing `ClientController`.

Create the following action if an equivalent implementation does not already exist.

Action Name `VerifiedClient`

### Responsibilities

1. Receive the selected client ID.
2. Retrieve the authenticated `UserSession` using the existing session helper.
3. Validate the session.
4. Obtain the required authentication values.
5. Call the existing Client Service verification method.
6. Handle the execution result.
7. Set the success or error notification using the existing notification mechanism.
8. Redirect to the Client Index page.

### Important Rules

- Do not execute database procedures directly from the controller.
- Do not place database logic in MVC actions.
- Do not expose authentication credentials to the browser.
- Follow existing HTTP method and anti-forgery conventions.
- Follow existing authorization and routing conventions.

---

## 5. Authentication and Session Management

Use the existing model

`Banyan.Entities.ViewModel.UserSession`

Retrieve these properties

 Property  Usage 
------
 `UserSession.Token`  Authentication token 
 `UserSession.SecretKey`  Authentication secret 
 `UserSession.ID`  Authenticated session user identifier 

### Critical ID Mapping Rule

The stored procedure requires `@ClientID`.

Do not assume that `UserSession.ID` represents the selected client ID.

Instead

- Retrieve the selected client ID from the Client Index action.
- Pass the selected client ID as `@ClientID`.
- Use session credentials for authentication.
- Let `sec.ValidatePrivilege` establish the authenticated user identity.

### Security Requirements

- Never expose Token or SecretKey in the browser.
- Never pass credentials through URLs.
- Never write credentials to logs.
- Never include credentials in exception messages.
- Handle expired or missing sessions using existing authentication behavior.
- Preserve the existing database privilege validation.

---

## 6. Service Layer Implementation

Use the existing Client Service interface and implementation.

Add a verification method only if an equivalent method does not already exist.

### Responsibilities

1. Receive the authenticated session information and selected client ID.
2. Validate required inputs using existing application conventions.
3. Pass the values to the Client Repository.
4. Return the repository execution result.
5. Follow existing exception handling conventions.

Do not execute SQL commands or stored procedures directly from the service layer.

Do not create a separate Client Verification service.

---

## 7. Repository Layer Implementation

Use the existing Client Repository interface and implementation.

Implement the verification operation using the project's existing database access conventions.

Stored Procedure

`[cl].[Client_Verify]`

### Required Parameters

 Parameter  SQL Type  Source 
---------
 `@Token`  VARBINARY(256)  UserSession.Token 
 `@SecretKey`  VARCHAR(100)  UserSession.SecretKey 
 `@ClientID`  INT  Selected client ID 

### Token Conversion

Convert Token to `VARBINARY(256)` using the existing token encoding convention.

Important

- Inspect existing authentication-related repository methods.
- Reuse the same token encoding implementation.
- Do not arbitrarily convert the token using a different encoding.
- Pass SecretKey as a secure database parameter.
- Do not concatenate values into SQL commands.

### Execution Rules

- Use the existing database connection mechanism.
- Use the existing stored procedure execution pattern.
- Use parameterized database commands.
- Follow existing transaction and exception handling conventions.
- Return an appropriate execution result to the service layer.

Do not create a new database connection mechanism or repository.

---

## 8. Database Stored Procedure

Use the existing SQL Server stored procedure

`[cl].[Client_Verify]`

Database `BanyanFin`

```sql
ALTER PROCEDURE [cl].[Client_Verify]
    @Token VARBINARY(256),
    @SecretKey VARCHAR(100),
    @ClientID INT
AS
BEGIN TRY
    SET NOCOUNT ON;

    DECLARE @UserID INT, @RoleID TINYINT;

    EXEC sec.ValidatePrivilege
        @Token,
        @SecretKey,
        @PrivilegeIDs = 2,
        @Verify = 1,
        @UserID = @UserID OUTPUT,
        @RoleID = @RoleID OUTPUT;

    UPDATE cl.Client
    SET
        IsVerified = 1,
        VerifiedBy = @UserID,
        VerifiedDate = GETDATE()
    WHERE
        ID = @ClientID
        AND IsVerified  1;

END TRY
BEGIN CATCH
    INSERT INTO core.EventLog
    VALUES (
        GETDATE(),
        OBJECT_NAME(@@PROCID),
        ERROR_NUMBER(),
        ERROR_MESSAGE(),
        ERROR_PROCEDURE(),
        ERROR_LINE(),
        'Failed'
    );

    THROW;
END CATCH
```

### Stored Procedure Behavior

The procedure

1. Validates the authenticated user's privilege using `sec.ValidatePrivilege`.
2. Uses `@PrivilegeIDs = 2`.
3. Uses `@Verify = 1`.
4. Retrieves the authenticated user ID into `@UserID`.
5. Updates the selected client.
6. Sets `IsVerified = 1`.
7. Sets `VerifiedBy = @UserID`.
8. Sets `VerifiedDate = GETDATE()`.
9. Prevents updating an already verified client.
10. Logs database errors and rethrows exceptions.

Important Do not modify the stored procedure unless explicitly required.

The database procedure is the final authority for authentication privilege validation and the verification update.

---

## 9. Client Index UI Implementation

Modify the existing Client Index page.

Add a new dropdown action

`Verified`

### UI Rules

- Reuse the existing client action dropdown.
- Follow existing Bootstrap 5 conventions.
- Use the existing client model or view model.
- Check the existing `IsVerified` property.
- Enable the action for unverified clients.
- Disable the action for verified clients.
- Preserve all existing dropdown actions.
- Do not duplicate existing UI components.

### Expected Behavior

Unverified client

The Verified action must be clickable and execute the `VerifiedClient` controller action with the selected client ID.

Verified client

The Verified action must be disabled and must not trigger the controller action.

Ensure that the server-side operation also protects against repeated verification attempts.

---

## 10. Bootstrap Notifications

After successful execution, display the following message

Client verified successfully.

Use the existing application notification mechanism.

Preferred implementation

- Existing TempData notification mechanism.
- Existing Bootstrap alert component.
- Existing shared notification partial, if available.

If no existing notification implementation exists, use Bootstrap 5 alert styling.

Example

```html
div class=alert alert-success alert-dismissible fade show
     role=alert
    Client verified successfully.
    button type=button
            class=btn-close
            data-bs-dismiss=alert
            aria-label=Close
    button
div
```

### Notification Rules

- Display success only after successful stored procedure execution.
- Redirect to Client Index after successful verification.
- Display the notification only once.
- Use the existing error notification mechanism for failures.
- Never expose SQL exceptions, tokens, or secret keys to the user.

---

## 11. Error Handling and Security

Follow existing BanyanFin authentication and exception handling conventions.

Handle

- Missing session.
- Expired session.
- Invalid client ID.
- Insufficient privilege.
- Database connection failure.
- Stored procedure execution failure.
- Duplicate verification attempts.

Security requirements

1. Preserve `sec.ValidatePrivilege`.
2. Never bypass privilege validation.
3. Never trust client-side verification status alone.
4. Never expose sensitive session values.
5. Use parameterized stored procedure execution.
6. Validate the selected client ID.
7. Prevent unauthorized or repeated verification requests.

---

## 12. Expected Implementation Flow

Follow this execution sequence

1. User opens Client Index.
2. Application loads the client list.
3. Application checks each client's `IsVerified` value.
4. Verified action is enabled or disabled accordingly.
5. User selects Verified for an unverified client.
6. `ClientController.VerifiedClient` receives the selected client ID.
7. Controller retrieves the authenticated `UserSession`.
8. Controller calls the Client Service.
9. Service calls the Client Repository.
10. Repository executes `[cl].[Client_Verify]`.
11. Stored procedure validates privilege.
12. Stored procedure updates the client verification fields.
13. Repository returns the execution result.
14. Service returns the result.
15. Controller displays the success notification.
16. Application redirects to Client Index.
17. Client Index displays the updated verification status.

---

## 13. Testing Requirements

Verify the following scenarios

 Scenario  Expected Result 
------
 Unverified client  Verified action enabled 
 Verified client  Verified action disabled 
 Verify valid client  Verification successful 
 Verify already verified client  No duplicate update 
 Valid authenticated session  Procedure executes 
 Expired session  Existing authentication behavior 
 Insufficient privilege  Verification rejected 
 Invalid Client ID  No unrelated record updated 
 Successful verification  Bootstrap success alert 
 Database failure  Existing error handling 
 Refresh Client Index  Updated status displayed 

---

## 14. Development Constraints

Strictly follow these rules

- Follow `skill-banyan_v1.md`.
- Use the existing layered architecture.
- Reuse existing client models and view models.
- Reuse existing service and repository implementations.
- Reuse existing database execution conventions.
- Reuse existing session retrieval helpers.
- Reuse existing notification components.
- Do not introduce duplicate functionality.
- Do not modify unrelated client functionality.
- Do not unnecessarily modify the stored procedure.
- Do not hardcode credentials.
- Maintain compatibility with .NET 10.
- Follow Bootstrap 5 conventions.

---

## 15. Completion Checklist

Before considering the task complete, verify

- [ ] Main BanyanFin development guidelines reviewed.
- [ ] Existing Client Index implementation inspected.
- [ ] Verified action added to the dropdown.
- [ ] Already verified clients have a disabled action.
- [ ] `VerifiedClient` controller action implemented.
- [ ] Existing Client Service updated.
- [ ] Existing Client Repository updated.
- [ ] Correct session values passed through the layers.
- [ ] Token converted using the existing encoding convention.
- [ ] Selected client ID correctly mapped to `@ClientID`.
- [ ] `[cl].[Client_Verify]` executed successfully.
- [ ] Existing privilege validation preserved.
- [ ] Bootstrap success notification implemented.
- [ ] Error handling verified.
- [ ] All affected projects build successfully.
- [ ] Existing client functionality remains unaffected.

---

## 16. Final Development Instructions

Before implementing

1. Inspect the existing source code.
2. Identify reusable implementations.
3. Determine the correct service and repository integration points.
4. Confirm session ID and client ID mapping.
5. Confirm token encoding conventions.
6. Review the existing notification mechanism.

Then implement the smallest necessary changes.

After implementation

1. Build all affected projects.
2. Resolve compilation errors introduced by the changes.
3. Review the modified files.
4. Verify the execution flow.
5. Provide a summary of modified files and implementation details.
6. Report any unresolved issues honestly.

Never assume an existing class, method, interface, or property name. Inspect the actual source code before using it.