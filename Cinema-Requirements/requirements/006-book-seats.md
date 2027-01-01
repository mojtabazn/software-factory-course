# Book seats

## Goal

A visitor reserves the chosen seats and pays later at the counter.

## Behaviour

Below the chosen seats the visitor types a name and an e-mail address and presses "Book". The next page confirms the booking: booking code, movie, day, time, auditorium, seats, total price, and the text "Please pay at the counter."

## Rules

- **A seat is never booked twice for one show**, also not when two visitors press "Book" at the same moment.
- All chosen seats are booked, or none.
- The server checks everything again: 1 to 8 seats, every seat belongs to the auditorium, the show has not started, the price.
- The booking stores the price at that moment. A later price change does not change it.
- Name: 1 to 100 characters. E-mail: at most 200 characters, with text on both sides of one `@`.
- The booking code has eight characters from `ABCDEFGHJKMNPQRSTUVWXYZ23456789` and comes from a secure random generator. It is unique.

## Special cases

- A chosen seat was taken in the meantime: "Seat C7 has just been taken. Please choose another one." The map is refreshed, and the other chosen seats and the typed text stay.
- The show has started in the meantime: "This show has started. You can no longer book it."
- "Book" is pressed twice: there is one booking.

## How we see that it works

- Book F1 and G1 in Red. The confirmation shows `€27.00`, and both seats are taken on the map.
- A test starts two bookings for the same seat at the same time, on a real SQLite file. Exactly one succeeds, the other gets "seat is taken".
- A test books C4 (taken) together with C6 (free). C6 is still free afterwards.

## Out of scope

Online payment, e-mail, and holding seats for some minutes.
