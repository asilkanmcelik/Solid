using SOLID.S;
using SOLID.O;
using SOLID.L;
using SOLID.I;

#region Single Responsibility Principle Example
MessageService messageService = new MessageService();
messageService.SendMessage("Hello!");
#endregion
#region Open/Closed Principle Example

IShape rectangle = new Rectangle(5, 10);
IShape triangle = new Triangle(5, 10);
Console.WriteLine("Rectangle Area: " + rectangle.Area());
Console.WriteLine("Triangle Area: " + triangle.Area());

#endregion
#region Liskov Substitution Principle Example
Planets Saturn = new Planets();
Pluto pluto = new Pluto();
Console.WriteLine(Saturn.GetPlanetInfo());
Console.WriteLine(pluto.GetPlutonInfo());
#endregion
#region Interface Segregation Principle Example
Circle circle = new Circle();
circle.HasArea();
square square = new square();
square.HasArea();
square.HasEdge();
#endregion
#region Dependency Inversion Principle Example
#endregion
