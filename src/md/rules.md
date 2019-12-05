```c#
# Color statement
color: -> "red"|"green"|"blue"|"violet"

# Team statement
team: -> "friendly"|"enemy"

# Aliance statement
aliance: -> "beast"|"human"

# What statement
what: -> color? team? ("live"|"dead")? aliance?

# Where statement
// We do not need "on table" since heroes do not wupport it
where: -> "in" team? "decks"|"hands"|"boxes"
          "in your" "deck"|"hand"|"box"
          "in stack"

# With statement
with: -> "with" "damage"|"hold"|"deathrattle"

# Number statement
num: -> num // num starts from 2, use "a" for one.

# Number of statement
numof: -> "number of" all_cards|all_heroes

# Card statement
card: -> a_card|num_cards|all_cards
a_card: -> "a" "random"? what* "card" where?
num_cards: -> num "random" what* "cards" where? // random is not optional
all_cards:->  what* "cards" where?

# Hero statement 
//Hheroes do not support "where"
hero: -> a_hero|num_heroes|all_heroes
a_hero: -> "a" "random"? what* "hero" with?
num_heroes: -> num "random" what* "heroes" with?
all_heroes-> what* "heroes" with?

# Unit statement
unit: -> a_unit|num_units|all_units
a_unit: -> "a" "random"? team? "unit"
num_unitss: -> num "random" what* "units" // random is not optional

all_units:-> team? "units"

# Idol statement
idol: -> an_idol|num_idols|all_idols|team_idols
an_idol: -> "a" team? ("idol"|"core"|"tower")
both_idols: -> "the both" ("idols"|"cores"|"towers")
all_idols:  -> "the" ("idols"|"cores"|"towers")
team_idols: -> "the" team "idols" // team is not optional!

# Card action
card_act: -> "draw"|"lock"|"discard"|"remove" "a card" "from your deck"?
          -> "draw"|"lock"|"discard" "all"|num "cards"

# Improve action
improve: -> "improve" (card|num_cards|all_cards)

# Add action
add: -> "add" "hold"|"headshot"|"mute" "to" hero|unit|idol

# Damage action
damage: -> "deal"|"restore" num "damage"|"health" "to" hero|unit|idol
        -> "deal damage equal to" numof "to" hero|unit|idol
        -> "deal damage twice more than" numof "to" hero|unit|idol
