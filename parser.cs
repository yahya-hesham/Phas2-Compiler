using System;
using System.Collections.Generic;

namespace WinFormsApp29
{
    public class Parser
    {
        private List<Class1> tokens;
        private int index = 0;

        public Parser(List<Class1> tokens)
        {
            this.tokens = tokens;
        }

        private Class1 CurrentToken()
        {
            if (index < tokens.Count)
                return tokens[index];
            return null;
        }

        private void Eat(string expectedType)
        {
            if (CurrentToken() != null && CurrentToken().Type == expectedType)
                index++;
            else
                throw new Exception("Syntax Error: Expected " + expectedType);
        }

        public void Parse()
        {
            Statement();
        }

        private void Statement()
        {
            if (CurrentToken() == null)
                throw new Exception("Empty Input");

            if (CurrentToken().Type == "Keyword")
            {
                Declaration();
            }
            else if (CurrentToken().Type == "Identifier")
            {
                Assignment();
            }
            else
            {
                throw new Exception("Invalid Statement");
            }
        }

        private void Declaration()
        {
            Eat("Keyword");
            Eat("Identifier");
            Eat("Assignment_Op");
            Eat("Number");
            Eat("Semicolon");
        }

        private void Assignment()
        {
            Eat("Identifier");
            Eat("Assignment_Op");
            Eat("Number");
            Eat("Semicolon");
        }
    }
}