using System.Collections.Generic;

public class RuleMap {

   Rule KwNUM = new RuleToken<NumNode>(TokenType.NUM, name: "KwNum");
   Rule KwComma = new RuleToken<Node>(TokenType.COMMA, name: "KwComma");
   Rule KwDot = new RuleToken<Node>(TokenType.DOT, name: "KwDot");
   Rule KwSOF = new RuleToken<Node>(TokenType.SOF, name: "KwSOF");
   Rule KwEOF = new RuleToken<Node>(TokenType.EOF, name: "KwEOF");
   Rule KwIF = new RuleToken<Node>(TokenType.IF, name: "KwIf");
   Rule KwELSE = new RuleToken<Node>(TokenType.ELSE, name: "KwElse");

   public Rule Color = new RuleToken<ColorNode>(TokenType.COLOR, "Color");
   public Rule KwTerminator, Expression, ELSEExp, IFExp, ProgramExp, Program, TerminatedExp;

   public RuleMap() {
      KwTerminator = new RuleOr<Node>(
         new List<RuleEntry>() {
            new RuleEntry(KwComma),
            new RuleEntry(KwDot)
         },
         "KwTerminator"
      );

      Expression = new RuleOr<Node>(
         new List<RuleEntry>() {
            new RuleEntry(KwNUM),
         },
         "Expression"
      );

      TerminatedExp = new RuleAnd<Node>(
         new List<RuleEntry>() {
            new RuleEntry(Expression),
            new RuleEntry(KwTerminator)
         },
         "TerminatedExp"
      );

      ELSEExp = new RuleAnd<Node>(
         new List<RuleEntry>() {
            new RuleEntry(KwELSE),
            new RuleEntry(TerminatedExp, RuleEntry.Requirements.ONE_OR_MORE)
         },
         "ElseExp"
      );

      IFExp = new RuleAnd<Node>(
         new List<RuleEntry>() {
            new RuleEntry(KwIF),
            new RuleEntry(TerminatedExp),
            new RuleEntry(TerminatedExp, RuleEntry.Requirements.ONE_OR_MORE),
            new RuleEntry(ELSEExp, RuleEntry.Requirements.ZERO_OR_MORE)
         },
         "IfExp"
      );

      ProgramExp = new RuleOr<Node>(
         new List<RuleEntry>() {
               new RuleEntry(IFExp),
               new RuleEntry(TerminatedExp)
         },
         "ProgramExp"
      );

      Program = new RuleAnd<Node>(
         new List<RuleEntry>() {
            new RuleEntry(KwSOF),
            new RuleEntry(ProgramExp, RuleEntry.Requirements.ONE_OR_MORE),
            new RuleEntry(KwEOF)
         },
         "Program"
      );
   }
}