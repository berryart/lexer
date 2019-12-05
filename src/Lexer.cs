using System.Collections.Generic;
using System;

public class Lexer {
   List<Token> tokens = new List<Token>();
   Dictionary<string, TokenType> tokensMap = new Dictionary<string, TokenType>() {
      {".", TokenType.DOT},
      {",", TokenType.COMMA},

      {"if", TokenType.IF},
      {"else", TokenType.ELSE},
      {"for", TokenType.FOR},
      {"repeat", TokenType.REPEAT},

      {"red", TokenType.COLOR},
      {"blue", TokenType.COLOR},
      {"green", TokenType.COLOR},
      {"violet", TokenType.COLOR},
   };

   int currPos;
   public Token CurrentToken {
      get; private set;
   }
   
   public Lexer(List<string> words) {
      this.MakeTokens(words);
      CurrentToken = tokens[currPos];

      Console.WriteLine("Tokens created:");
      foreach (Token t in this.tokens)
         Console.WriteLine(t);
      Console.WriteLine("Current token: " + CurrentToken);
   }

   public void Advance() {
      currPos += 1;
      if (currPos >= tokens.Count) {
         CurrentToken = new Token(TokenType.EOF);
         return;
      }
      CurrentToken = tokens[currPos];
   }

   bool IsNumber(string character) {
      int n;
      return int.TryParse(character, out n);
   }

   void MakeTokens(List<string> words) {
      tokens.Add(new Token(TokenType.SOF));

      foreach (string word in words) {
         if (IsNumber(word)) {
            tokens.Add(new Token(TokenType.NUM, word));
            continue;
         }

         if (!tokensMap.ContainsKey(word))
            throw new Exception("Unable to make tokens: unknown word found - " + word);

         tokens.Add(new Token(tokensMap[word], word));
      }

      tokens.Add(new Token(TokenType.EOF));
   }
}