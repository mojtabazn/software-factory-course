# Manage movies

## Goal

Staff add a new movie and correct mistakes, without a programmer.

## Behaviour

Under `/staff/movies` staff see all movies, add one, change one, and remove one.

## Rules

- The rules for a movie are the ones that exist already, see "List movies". They live in one place.
- Two movies cannot have the same title. Upper and lower case do not matter.
- A movie with shows, past or coming, cannot be removed.
- Removing asks "Are you sure?" first.

## Special cases

- A field is wrong: the message is next to the field, and everything typed stays.
- The movie has shows: "This movie has shows and cannot be removed."
- Somebody else removed the movie in the meantime: "This movie no longer exists."

## How we see that it works

- Add a movie. It is on the home page at the right place in the list.
- Try a duration of 0 and of 401: both are refused.

## Out of scope

Posters, importing movies, and planning shows.
