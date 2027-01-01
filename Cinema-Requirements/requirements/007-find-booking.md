# Find my booking

## Goal

A visitor lost the confirmation page and wants to see the booking again.

## Behaviour

A page "My booking" asks for the booking code and the e-mail address. When both are right, it shows the same facts as the confirmation.

## Rules

- Upper and lower case do not matter, in both fields. Spaces around the text are ignored.
- A wrong code and a wrong e-mail address give the same message, so nobody can find out which codes exist.
- After five wrong tries in fifteen minutes from one address on the internet, the page refuses new tries for fifteen minutes.
- The code and the e-mail address never appear in the address of a page or in a log.

## Special cases

- Not found: "We cannot find a booking with this code and e-mail address."
- Too many tries: "Too many tries. Please wait 15 minutes."

## How we see that it works

- Make a booking and find it with the code in lower case.
- The right code with another e-mail address gives the "not found" message.
- With a fixed clock: the sixth wrong try is refused, and fifteen minutes later a right try works.

## Out of scope

Changing or cancelling the booking, and accounts.
