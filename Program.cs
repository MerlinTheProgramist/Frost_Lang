using System;
using System.Linq;
using System.Collections.Generic;


namespace Frost
{
    public static class ErrorHandeling
    {
        public static bool hadError = false,
                           hadRuntimeError = false;
        public static void Error(int line, String message)
        {
            report(line, "", message);
        }
        public static void report(int line, String where, String message)
        {
            Console.WriteLine($"[line{line+1}] Error {where} : {message}");
            hadError = true;
        }
        public static void error(Token token, String message)
        {
            if (token.type == TokenType.EOF)
            {
                report(token.line, "at end", message);
            }
            else
            {
                report(token.line, " at '" + token.lexeme + "'", message);
            }
        }
        public static void runtimeError(RuntimeError error) 
        {
            Console.WriteLine(error.Message + $"\n[line {error.token.line+1}]");
            hadRuntimeError = true;
        }
    }

    public class FrostLang
    {
        public static void Main(string[] args)
        {
            if (args.Length > 1)
            {
                Console.WriteLine("To many arguments");
                System.Environment.Exit(64);
            }
            else if (args.Length == 1)
            {
                runFile(args[0]);
            }
            else
            {
                runPrompt();
            }
        }
        /*
        public static void Main(String[] args) {
            Expr expression = new Binary(
                new Unary(
                    new Token(TokenType.MINUS, "-", null, 1),
    :                new Literal(123)),
                new Token(TokenType.STAR, "*", null, 1),
                new Grouping(
                    new Literal(45.67)));

            Console.WriteLine(new AstPrinter().print(expression));
        }
        */


        private static void runFile(String path)
        {
            string text = System.IO.File.ReadAllText(path);
            run(text);

            if (ErrorHandeling.hadError) System.Environment.Exit(65);
            if (ErrorHandeling.hadRuntimeError) System.Environment.Exit(70);
        }
        private static void runPrompt()
        {
            while (true)
            {
                Console.Write(">");
                String line = Console.ReadLine() ?? "";
                if (line == null || line == "exit") break;
                run(line);
                ErrorHandeling.hadError = false;
            }
        }

        private static void run(String source)
        {
            
            
            Scanner scanner = new Scanner(source);
            List<Token> tokens = scanner.ScanTokens();

            Parser parser = new Parser(tokens);

            if(ErrorHandeling.hadError) return;
            
            

            

            

            
            /* Single statement
            Expr expression = parser.parse();

            if (ErrorHandeling.hadError) return;

            interpreter.interpret(expression);
            */

            //Console.WriteLine(new AstPrinter().print(expression));


            
            foreach (Token token in tokens)
            {
                if(token.type == TokenType.ENDLINE)
                    Console.WriteLine();
                else
                    Console.Write(token.type+ " ");
            }
            Console.WriteLine();

            List<Stmt> statements = parser.parse();

            Interpreter interpreter = new Interpreter();
            interpreter.interpret(statements);
            
        }
    }


}

