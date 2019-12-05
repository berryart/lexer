using System;

public enum TokenType {
   _NONE_,
   SOF,
   EOF,
   COMMA,
   DOT,
   NUM,
   IF,
   ELSE,
   FOR,
   REPEAT,

   COLOR,
}

public class Token {
   public TokenType Type {
      get; private set;
   }
   
   public string Value {
      get; private set;
   }

   public Token(TokenType type, string value=null) {
      Type = type;
      Value = value;
   }

   public override string ToString() {
      return $"[type: {Type}, value: {Value}]";
   }
}

