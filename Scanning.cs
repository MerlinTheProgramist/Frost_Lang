
using System;
using System.Collections.Generic;
namespace Frost{
    public class Token
    {
        public TokenType type;
        public string lexeme;
        public Object? literal;
        public int line;

        public Token(TokenType type, String lexeme, Object? literal, int line)
        {
            this.type = type;
            this.lexeme = lexeme;
            this.literal = literal;
            this.line = line;
        }
        override public string ToString()
        {
            return type + " " + lexeme + " "+ literal;
        }
    }

    public class Scanner
    {
        private static Dictionary<string,TokenType> keywords = new Dictionary<string, TokenType>()
        {
            {"and",    TokenType.AND},
            {"class",  TokenType.CLASS},
            {"else",   TokenType.ELSE},
            {"false",  TokenType.FALSE},
            {"for",    TokenType.FOR},
            {"fun",    TokenType.FUN},
            {"if",     TokenType.IF},
            {"nil",    TokenType.NIL},
            {"or",     TokenType.OR},
            {"xor",    TokenType.XOR},
            {"print",  TokenType.PRINT},
            {"return", TokenType.RETURN},
            {"super",  TokenType.SUPER},
            {"this",   TokenType.THIS},
            {"true",   TokenType.TRUE},
            {"var",    TokenType.VAR},
            {"while",  TokenType.WHILE},
        };
        private string source;
        private List<Token> tokens = new List<Token>();
        private int start=0,current=0,line=0;


        public Scanner(String source)
        {
            this.source = source;
        }

        public List<Token> ScanTokens()
        {
            while(!isAtEnd())
            {
                start = current;
                scanToken();
            }
            
            tokens.Add(new Token(TokenType.EOF, "",null,line));
            return tokens;
        }
        private bool isAtEnd()
        {
            return current >=source.Length;
        }
        private void scanToken()
        {
            char c = advance();
            switch (c){
                // Lexemes
                case '(': addToken(TokenType.LEFT_PAREN); break;
                case ')': addToken(TokenType.RIGHT_PAREN); break;
                case '{': addToken(TokenType.LEFT_BRACE); break;
                case '}': addToken(TokenType.RIGHT_BRACE); break;
                case ',': addToken(TokenType.COMMA); break;
                case '.': addToken(TokenType.DOT); break;
                case ':': addToken(TokenType.COLON); break;
                case ';': addToken(TokenType.SEMICOLON); break;
                case '*': addToken(TokenType.STAR); break;                 

                // Flake
                case '#': addToken(TokenType.FLAKE); break;

                // Operators
                case '-': 
                    addToken(match('-') ? TokenType.MINUS_MINUS : TokenType.MINUS); 
                    break;

                case '+': 
                    addToken(match('=') ? TokenType.PLUS_EQUAL : (match('+') ? TokenType.PLUS_PLUS : TokenType.PLUS)); 
                    break;
                case '!':
                    addToken(match('=') ? TokenType.BANG_EQUAL : TokenType.BANG);
                    break;
                case '=':
                    addToken(match('=') ? TokenType.EQUAL_EQUAL : TokenType.EQUAL);
                    break;
                case '<':
                    addToken(match('=') ? TokenType.LESS_EQUAL : TokenType.LESS);
                    break;
                case '>':
                    addToken(match('=') ? TokenType.GREATER_EQUAL : TokenType.GREATER);
                    break;

                

                // Longer Lexemes
                case '/':
                    if (match('/')) {
                        // A commentg oes until the end of the line.
                        while (peek() != '\n' && !isAtEnd()) advance();
                    } 
                    else if(match('*'))
                    {
                        while(!(match('*') && match('/')  && !isAtEnd())) advance();
                    }
                    else
                    {
                        addToken(TokenType.SLASH);
                    }
                    break;

                // White Spaces
                case ' ':
                case '\r':
                case '\t':
                    break;

                // New Line
                case '\n':
                    line++;
                    //addToken(TokenType.ENDLINE);
                    break;

                // String
                case '"': stringType(); break;

                default:
                    if (isDigit(c)) {
                        numberType();
                    } else if (isAlpha(c)) {
                        identifierType();
                    } else {
                        ErrorHandeling.error(line,$"Unexpected character '{c}'");
                    }
                    break;
            }
            
        }
        private char advance(){
            return source[current++];
        }
        private void addToken(TokenType type){
            addToken(type, null);
        }
        private void addToken(TokenType type, Object? literal)
        {
            string text = source.Substring(this.start,this.current-this.start);
            tokens.Add(new Token(type,text,literal,line));
        }

        private bool match(char expected) {
            if (isAtEnd()) return false;
            if (source[current] != expected) return false;

            current++;
            return true;
        }

        private Char peek()
        {
            if(isAtEnd()) return '\0';
            return source[current];
        }
        private char peekNext() {
            if (current + 1 >= source.Length) return '\0';
            return source[current + 1];
        } 

        private void stringType()
        {
            while (peek() != '"' && !isAtEnd()) {
                if (peek() == '\n') line++;
                advance();
            }

            if (isAtEnd()) {
                ErrorHandeling.error(line, "Unterminated string.");
                return;
            }

            // The closing ".
            advance();

            // Trim the surrounding quotes.
            String value = source.Substring(start + 1, current - start - 2);
            addToken(TokenType.STRING, value);
        }
        private void numberType()
        {
            while (isDigit(peek())) advance();

            // Look for a fractional part.
            if (peek() == '.' && isDigit(peekNext())) {
            // Consume the "."
            advance();

            while (isDigit(peek())) advance();
            }

            addToken(TokenType.NUMBER,
                Double.Parse(source.Substring(start, current -start)));
        }
        private void identifierType()
        {
            while (isAlphaNumeric(peek())) advance();

            string text = source.Substring(start,current-start);

            if (keywords.ContainsKey(text))
                addToken(keywords[text]);
            else
                addToken(TokenType.IDENTIFIER);
        }

        private bool isDigit(char c) {
        return c >= '0' && c <= '9';
        } 
        private bool isAlpha(char c) {
        return (c >= 'a' && c <= 'z') ||
            (c >= 'A' && c <= 'Z') ||
                c == '_';
        }
        private bool isAlphaNumeric(char c) {
            return isAlpha(c) || isDigit(c);
        }
    }
    public enum TokenType {
    // Single-character tokens.
    LEFT_PAREN, RIGHT_PAREN, LEFT_BRACE, RIGHT_BRACE,
    COMMA, DOT, MINUS, PLUS, COLON, SEMICOLON, SLASH, STAR, ENDLINE,
    FLAKE,

    // One or two character tokens.
    BANG, BANG_EQUAL,
    EQUAL, PLUS_EQUAL ,EQUAL_EQUAL, PLUS_PLUS, MINUS_MINUS,
    GREATER, GREATER_EQUAL,
    LESS, LESS_EQUAL,

    // Literals.
    IDENTIFIER, STRING, NUMBER,

    // Keywords.
    AND, CLASS, ELSE, FALSE, FUN, FOR, IF, NIL, OR, XOR,
    PRINT, RETURN, SUPER, THIS, TRUE, VAR, WHILE,

    EOF
    }
}
