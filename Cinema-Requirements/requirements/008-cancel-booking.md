# Cancel a booking

## Goal

A visitor cannot come and gives the seats back.

## Behaviour

A booking found under "My booking" has a button "Cancel booking". After a question "Are you sure?" the booking is cancelled and its seats are free again.

## Rules

- Possible until 60 minutes before the show starts. At exactly 60 minutes it is still possible.
- The server checks the booking code, the e-mail address and the time again.
- A cancelled booking is kept and marked as cancelled, with the time. Only its seats are given back.
- The booking still shows which seats it had.

## Special cases

- Too late: there is no button, but the text "You can cancel until 60 minutes before the show."
- Already cancelled: the page shows "Cancelled" and no button. Cancelling twice changes nothing.

## How we see that it works

- Book C7, cancel, and book C7 again as another visitor.
- With a fixed clock and a show at 20:00: cancelling works at 19:00 and is refused at 19:01.

## Out of scope

Giving money back, and cancelling only some of the seats.
