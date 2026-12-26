using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace LearningCsharpLibrary.Fundamentals
{
    public class LearningExpressionTrees : INotable, IDemo
    {
        public string Note { get; } =
        @"Represents a strongly typed lambda expression as a data structure in the form of an expression tree.
        https://docs.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/expression-trees/";

        public void Demo()
        {
            Func<int, bool> deleg = i => i < 5;
            Console.WriteLine("deleg(4) = {0}", deleg(4));

            Expression<Func<int, bool>> expr = i => i < 5;

            Func<int, bool> deleg2 = expr.Compile();
            Console.WriteLine("deleg2(4) = {0}", deleg2(4));

            DoInspectingExample(expr);
            DoBuildingExample();
            DoVisitorExample(expr);
            DoPropertyNameExample();
        }

        private void DoInspectingExample(Expression<Func<int, bool>> expression)
        {
            // Delegat można tylko wywołać, a drzewo da się przeanalizować.
            // Dzięki temu Entity Framework zamienia lambdę na SQL.
            BinaryExpression body = (BinaryExpression)expression.Body;
            Console.WriteLine($"{expression}: left = {body.Left}, operation = {body.NodeType}, right = {body.Right}");
        }

        private void DoBuildingExample()
        {
            // Ręczne zbudowanie: number => number * 2 + 1
            ParameterExpression number = Expression.Parameter(typeof(int), "number");
            Expression body = Expression.Add(
                Expression.Multiply(number, Expression.Constant(2)),
                Expression.Constant(1));
            Expression<Func<int, int>> expression = Expression.Lambda<Func<int, int>>(body, number);

            // Compile jest kosztowne - wynik warto zapamiętać.
            Func<int, int> function = expression.Compile();
            Console.WriteLine($"{expression}, for 5: {function(5)}");
        }

        private void DoVisitorExample(Expression<Func<int, bool>> expression)
        {
            // Drzewa są niemodyfikowalne: visitor tworzy nowe drzewo ze zmianami.
            Expression changed = new LessThanToGreaterThanVisitor().Visit(expression);
            Console.WriteLine($"{expression} -> {changed}");
        }

        private void DoPropertyNameExample()
        {
            Console.WriteLine($"Property: {GetPropertyName<string, int>(text => text.Length)}");
        }

        private string GetPropertyName<T, TProperty>(Expression<Func<T, TProperty>> expression)
        {
            return expression.Body is MemberExpression member
                ? member.Member.Name
                : throw new ArgumentException("Expected property access", nameof(expression));
        }

        private class LessThanToGreaterThanVisitor : ExpressionVisitor
        {
            protected override Expression VisitBinary(BinaryExpression node)
            {
                return node.NodeType == ExpressionType.LessThan
                    ? Expression.GreaterThan(Visit(node.Left), Visit(node.Right))
                    : base.VisitBinary(node);
            }
        }
    }
}