using System.Collections.Generic;
using System;

public class RuleEntry {
   public enum Requirements {ONE, OPT, ONE_OR_MORE, ZERO_OR_MORE} 
   public Requirements Required {
      get; private set;
   }
   public Rule Rule {
      get; private set;
   }
   public RuleEntry(Rule rule, Requirements req = Requirements.ONE) {
      if (rule == null)
         throw new Exception("Unable to make entry: rull is null!");
      Rule = rule;
      Required = req;
   }
}

public abstract class Rule {
   protected string name;

   public virtual TokenType ExpectedToken {
      get;
   }

   public virtual bool CanParse(TokenType tokenType) {
      return false;
   }

   public virtual Node Parse(Lexer lexer) {
      return null;
   }
}

public class RuleToken<T>: Rule where T: Node, new() {
   TokenType startToken;

   public override TokenType ExpectedToken {
      get { return startToken; }
   }

   public RuleToken(TokenType startTokenType, string name) {
      this.startToken = startTokenType;
      this.name = name;
   }

   public override bool CanParse(TokenType tokenType) {
      return tokenType == startToken;
   }

   public override Node Parse(Lexer lexer) {
      if (!CanParse(lexer.CurrentToken.Type))
         throw new Exception("Unexpected token " + lexer.CurrentToken.Type + " expecting " + startToken);

      var node = new T();
      node.TokenValue = lexer.CurrentToken.Value;

      return node;
   }
}

public class RuleAnd<T>: Rule where T: Node, new() {
   List<RuleEntry> entries;

   public override TokenType ExpectedToken {
      get { return entries[0].Rule.ExpectedToken; }
   }

   public RuleAnd(List<RuleEntry> entries, string name) {
      this.entries = entries;
      this.name = name;
   }

   public override bool CanParse(TokenType tokenType) {
      return entries[0].Rule.CanParse(tokenType);
   }

   public override Node Parse(Lexer lexer) {
      if (!CanParse(lexer.CurrentToken.Type))
         throw new Exception("Unable to parse AND rule: unexpected token " + lexer.CurrentToken.Type + " expecting " + ExpectedToken);

      var node = new T();

      foreach (RuleEntry entry in entries) {
         node.AddTrunk(entry.Rule.Parse(lexer));
         lexer.Advance();
      }

      return node;
   }
}

public class RuleOr<T> : Rule where T : Node, new() {
   List<RuleEntry> entries;

   public override TokenType ExpectedToken {
      get { return entries[0].Rule.ExpectedToken; }
   }

   public RuleOr(List<RuleEntry> entries, string name) {
      this.entries = entries;
      this.name = name;
   }

   public override bool CanParse(TokenType tokenType) {
      foreach (RuleEntry entry in entries) {
         if (entry.Rule.CanParse(tokenType))
            return true;
      }
      return false;
   }

   public override Node Parse(Lexer lexer) {
      if (!CanParse(lexer.CurrentToken.Type))
         throw new Exception("Unable to parse OR rule: unexpected token " + lexer.CurrentToken.Type + " expecting " + ExpectedToken);

      foreach (RuleEntry entry in entries) {
         if (entry.Rule.CanParse(lexer.CurrentToken.Type))
            return entry.Rule.Parse(lexer);
      }

      return null;
   }
}

