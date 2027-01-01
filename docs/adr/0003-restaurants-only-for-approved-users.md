# 0003. Restaurants only for approved users

- **Status:** Accepted
- **Date:** 2026-12-27
- **Supersedes:** the separate anonymous and approved-staff DTOs in [0002](0002-clean-architecture-and-cqrs.md)

## Context

The first plan had a public side: anyone with the link could see which managers are on duty and the full schedule, by name. Only phone numbers and photos needed an approved account.

Before the sign-in was built, this was reconsidered:

- **Names and working hours are personal data too.** A public schedule tells strangers when a named person is at work, and when they are not.
- **Visitors don't need it.** The app is for restaurant staff, and every staff member can have an account.
- **Two versions of the same data are easy to mix up.** Every new field would need a decision about which version it belongs to, and one mistake would publish it.

## Decision

Only approved users see anything about a restaurant.

| Who | Sees |
| --- | --- |
| Not signed in, or not approved | nothing; the web app asks them to sign in |
| Staff and Admin | their own restaurant |
| SuperAdmin | every restaurant |

**One lock.** All endpoints under `/api/restaurants/{slug}` share one route group with the `RestaurantAccess` policy. Its handler loads the account from the database on every request, so a removed user is refused at once, even with a valid cookie. Without a clear "yes", the answer is "no".

**No hints.** Staff get the same 403 for another restaurant and for one that doesn't exist, and the web app shows "Not found" for both. Sign-in gives the same answer for an unknown email and a wrong password.

**One version of the data.** There are no anonymous DTOs any more. A DTO still holds only what its screen needs.

**The web app's redirect to the sign-in page is for convenience.** It protects nothing; the API does.

## Alternatives considered

- **Keep names and schedules public:** the quickest to use, but it publishes personal data for no benefit to staff.
- **A secret link per restaurant:** no accounts needed, but a link gets forwarded, can't be taken away from one person, and doesn't show who used it.
- **Checking access in every handler:** the same protection, but one forgotten check is a leak. With the route group, a new endpoint inside it is locked by default.
- **Reading the restaurant and role from the cookie instead of the database:** saves one query per request, but a removed user keeps access until the cookie is checked again. At about 30 users the query costs nothing noticeable.

## Consequences

- **Easier:** one rule to explain and test; new endpoints for a restaurant are protected by default, and a test fails if any other endpoint is open by mistake.
- **Harder:** new staff see nothing until an admin approves them. Emailing the admins about new accounts, and invitations that skip the approval, are planned to shorten that wait.
- **Revisit if:** restaurants ask for a screen without sign-in, for example a tablet in the kitchen that shows who is on duty.
