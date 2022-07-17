using System;
using System.Linq;
using System.Collections.Generic;


namespace Frost
{
    public static class ErrorHandeling
    {
        public static bool hadError = false,
                           hadRuntimeError = false;
        public static void error(int line, String message)
        {
            report(line, "", message);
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

        public static void warning(Token token, String message)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"\n[Line{token.line+1}] Waring : {message}");
        }

        private static void report(int line, String where, String message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"\n[line{line+1}] Error {where} : {message}");
            hadError = true;
        }
        public static void runtimeError(RuntimeError error) 
        {
            if(error.token is not null)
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
        
        private static Interpreter interpreter = new Interpreter();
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
                ErrorHandeling.hadError = false;
                Console.Write("> ");

                Scanner scanner = new Scanner(Console.ReadLine()??"");
                List<Token> tokens = scanner.ScanTokens();

                Parser parser = new Parser(tokens);
                Object? syntax = parser.ParseRepl();

                if(ErrorHandeling.hadError) continue;

                if(syntax is List<Stmt>)
                {
                    interpreter.interpret((List<Stmt>)syntax);
                }
                else if(syntax is Expr)
                {
                    String? result = interpreter.interpret((Expr)syntax);
                    if(result is not null)
                        Console.WriteLine("= " + result);
                }
            }
        }

        private static void run(String source)
        {
            
            
            Scanner scanner = new Scanner(source);
            List<Token> tokens = scanner.ScanTokens();

            Parser parser = new Parser(tokens);
            List<Stmt> statements = parser.parse();

            if(ErrorHandeling.hadError) return;

            Resolver resolver = new Resolver(interpreter);
            resolver.resolve(statements);


            interpreter.interpret(statements);            
        }

        private static void printTokens(List<Token> tokens)
        {
            foreach (Token token in tokens)
            {
                if(token.type == TokenType.ENDLINE)
                    Console.WriteLine();
                else
                    Console.Write(token.type+ " ");
            }
            Console.WriteLine();
        }
    }


}

