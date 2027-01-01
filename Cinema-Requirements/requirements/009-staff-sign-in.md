# Staff sign-in

## Goal

Only staff can open the pages that change the cinema.

## Behaviour

The page `/staff` asks for a password. With the right one, staff see an empty start page with a "Sign out" button. Later requirements add pages there.

## Rules

- There is one shared staff password and no user names.
- The app knows only a hash of the password, from the setting `Staff:PasswordHash`. Use the password hasher of ASP.NET Core. No password or hash is in the repository.
- The `README.md` of the product explains how to make the hash and where to put it with `dotnet user-secrets`.
- Sign-in uses a secure cookie of ASP.NET Core and ends after eight hours.
- Every page below `/staff` needs the sign-in, and the server checks it. A page added later is protected without extra work.
- After five wrong passwords in fifteen minutes from one address on the internet, new tries are refused for fifteen minutes. Reuse the solution of "Find my booking".

## Special cases

- Wrong password: "This password is not right."
- No hash is configured: nobody can sign in, and the page says "Staff sign-in is not set up." The website for visitors works.

## How we see that it works

- Open `/staff/anything` without sign-in: you land on the sign-in page.
- Sign in, sign out, and use the back button of the browser: a click asks for the password again.

## Out of scope

More than one role, user names, and "forgot my password".
