# Card statement. Return: card or list of cards
```c#
card  -> name | state
name  -> "'Card's nice name'"
state -> which (flt)* cls (plc)?
which -> "a"|"the"|"random"|"all"|"your"...
flt   -> "friendly"|"red"|"damaged"|"2-cost"...
cls   -> "core"|"tower"|"hero"
plc   -> ("on"|"in") & "table"|"hand"|"deck"|"box
```

# Card State statement. Return: true or false
state -> ("is"|"was") ("not")? cond (when)?
cond  -> "damaged"|"dead"|"played"|"killed"...
when  -> "this round", "last round"...

# General statement. Return: number or true or false
expr  -> NUMBER |
         card state |
         ("there is"|"there are")? ("no")? card |
         bool
bool  -> expr ("and"|"or") expr|"not" expr

# Trace node statement. Return: target card or cards
trace -> act attr (opr expr ("to" card)?)?
act   -> "deal"|"set"|"add"...
attr  -> "damage"|"health"|"hold"|"immune"...
opr   -> "equal to"|"twice more than"|"twice less than"

# Move card statement. Return: card or cards
move  -> act ("a"|NUMBER|expr) "card"
act   -> "draw"|"discard"

# If statement. Return: result of expr
if    -> "if" expr "then" expr ("else" expr)?

# When statement. Return: result of expr
when  -> "when" event "," (trace | move)
event -> (which|flt)? "turn started"|"hero killed"...

# It statement. Return: result of the last executed expr
it    -> "it"
(Example: Deal 5 damage, if "it" state then...) - state -> "is killed"
