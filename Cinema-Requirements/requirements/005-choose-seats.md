# Choose seats and see the price

## Goal

A visitor chooses seats and always knows what they cost together.

## Behaviour

On the seat map, a click on a free seat chooses it. Another click lets it go. Below the map the page shows the chosen seats and the total price.

## Rules

- At most eight seats.
- A taken seat cannot be chosen.
- The total is the sum of the seat prices in `docs/PRODUCT.md`. `Cinema.Core` calculates it.
- The chosen seats are listed by row and then by number: `A2, A10, B1`.
- Nothing is stored. Another visitor can still choose the same seats.

## Special cases

- A ninth seat is not chosen, and the page says "You can choose up to 8 seats."
- Nothing is chosen: "Choose your seats on the map."

## How we see that it works

- In Red, choose F1 and G1: total `€27.00`. Let G1 go: `€12.00`.
- Choose seats with only the keyboard.

## Out of scope

Making the booking, and holding seats for some minutes.
