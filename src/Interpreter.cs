using System;

public class Interpreter {
   Lexer lexer;
   RuleMap map;

   public Interpreter(Lexer lexer, RuleMap map) {
      this.lexer = lexer;
      this.map = map;
   }

   public void Run() {
      var rootNode = map.Program.Parse(lexer);
      Console.WriteLine("Root node created: " + rootNode);
   }
}