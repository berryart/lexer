using System;
using System.Collections.Generic;

public class Node {
   protected List<Node> trunks;
   public string TokenValue;

   public Node() {

   }

   public void AddTrunk(Node trunk) {
      if (trunks == null)
         trunks = new List<Node>();
      trunks.Add(trunk);
   }

   public virtual Object Execute() {
      throw new Exception("Unimplemented Execute method!");
   }
}

public class NumNode: Node {
   public override Object Execute() {
      return "Numeric value is: " + TokenValue;
   }
}
