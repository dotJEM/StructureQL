grammar StructureQL;

query
    : (match | object) EOF
    ;

array
    : '[' (lower=number)? '..' (upper=number)? ']' elementQuery=part
    ;

object
    : '{' match (',' match)* '}' 
    ;

property
    : (STRING | INTEGER | QUOTED_STRING) (':' part)?
    ;

part
    : recursiveMatchAll | simpleMatchAll | array | object
    ;

match
    : recursiveMatchAll | simpleMatchAll | property
    ;

recursiveMatchAll
    : '**'
    ;

simpleMatchAll
    : '*'
    ;

number
    : INTEGER
    ;

/* ================================================================ *
 * =                     LEXER                                    = *
 * ================================================================ */

// DOUBLE_STAR: '**';
// SINGLE_STAR: '*';

fragment DIGIT        
    : '0' .. '9'
    ;

fragment ESC
    : '\\' (["\\/bfnrt] | 'u' HEX HEX HEX HEX)
    ;

fragment HEX
    : [0-9a-fA-F]
    ;

fragment CHAR
    : ~( ' ' | '\t' | '\n' | '\r' | '\u3000' | '*' | '{' | '}' | '[' | ']' | ':' | ',' | '.' | '"' | '\\' )
    ;

WS : (' '|'\t'|'\r'|'\n'|'\u3000') -> skip;

INTEGER 
    : DIGIT+
    ;

STRING 
    : CHAR+
    ;

QUOTED_STRING
    : '"' (ESC | ~["\\\u0000-\u001F])* '"'
    ;