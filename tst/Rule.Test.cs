using NUnit.Framework;
using System.Collections.Generic;

public class RuleTest {
   [Test]
   public void can_parse() {
      var rule = new RuleToken<Node>(TokenType.NUM, "num_rule");
      var res = rule.CanParse(TokenType.NUM);
      Assert.IsTrue(res);
   }
}

public class RuleAndTest {
   [Test]
   public void can_parse() {
      var tokRule = new RuleToken<Node>(TokenType.NUM, "num_rule");
      var entries = new List<RuleEntry>(){new RuleEntry(tokRule)};
      var rule = new RuleAnd<Node>(entries, "and_rule");
      var res = rule.CanParse(TokenType.NUM);
      Assert.IsTrue(res);
   }

   [Test]
   public void parse() {
      var tokRule = new RuleToken<Node>(TokenType.NUM, "num_rule");
      var entries = new List<RuleEntry>() { new RuleEntry(tokRule) };
      var rule = new RuleAnd<Node>(entries, "and_rule");
   }
}

public class RuleOrTest {
   [Test]
   public void can_parse() {
      var tokRule = new RuleToken<Node>(TokenType.NUM, "num_rule");
      var entries = new List<RuleEntry>() { new RuleEntry(tokRule) };
      var rule = new RuleOr<Node>(entries, "and_rule");
      var res = rule.CanParse(TokenType.NUM);
      Assert.IsTrue(res);
   }
}
