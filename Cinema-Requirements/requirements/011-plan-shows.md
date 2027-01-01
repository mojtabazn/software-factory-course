# Plan shows

## Goal

Staff decide which movie plays when and where.

## Behaviour

Under `/staff/shows` staff choose a day and see the shows of that day for each auditorium. They add a show with movie, auditorium and start time, and remove a show.

## Rules

- A show takes the duration of the movie plus 20 minutes for cleaning.
- Two shows in one auditorium never overlap. A show may start exactly when the time of the one before ends.
- Also check shows that start before midnight and end the next day.
- A new show starts in the future, at most 60 days from today.
- A show with bookings, also cancelled ones, cannot be removed.

## Special cases

- Overlap: "Red is busy from 19:00 to 21:05 with <movie>."
- The show has bookings: "This show has bookings and cannot be removed."
- The duration of a movie changes later: existing shows stay, also when they now overlap.

## How we see that it works

A movie of 105 minutes starts in Red at 19:00, so Red is busy until 21:05:

- A new show in Red at 21:04 is refused, at 21:05 accepted.
- A new show in Blue at 19:00 is accepted.
- A show at 23:30 blocks 00:30 of the next day.

## Out of scope

Moving a show, repeating a show every day, and other cleaning times.
