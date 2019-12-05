using NUnit.Framework;
using System.Collections.Generic;


public class RuleMapTest {
   [Test]
   public void kw_terminator() {
      // Make sure map car parse default tokens
      var map = new RuleMap();
      var words = new List<string>(){".", ","};
      var lexer = new Lexer(words);
      lexer.Advance(); // Skip SOF token

      var node = map.KwTerminator.Parse(lexer);

      Assert.IsInstanceOf(typeof(Node), node);
   }

   [Test]
   public void program() {
      // Make sure map can parse the whole program
      var map = new RuleMap();
      var words = new List<string>() {"5", "."};
      var lexer = new Lexer(words);

      var node = map.Program.Parse(lexer);

      Assert.IsInstanceOf(typeof(Node), node);
   }

   [Test]
   public void color() {
      // Make sure map can parse color token
      var map = new RuleMap();
      var words = new List<string>() { "red", "." };
      var lexer = new Lexer(words);
      lexer.Advance(); // Skip SOF token

      var node = map.Color.Parse(lexer);

      Assert.IsInstanceOf(typeof(ColorNode), node);

   }
}

