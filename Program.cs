using StudentAPI.CQRS;
using StudentAPI.CQRS.Commands;
using StudentAPI.CQRS.Queries;
using StudentAPI.Models;
using StudentAPI.Repositories;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();


builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// your CQRS services & handlers
builder.Services.AddSingleton<IStudentRepository, InMemoryStudentRepository>();
builder.Services.AddSingleton<IMediator, SimpleMediator>();
builder.Services.AddTransient<ICommandHandler<AddStudentCommand, Student>, AddStudentCommandHandler>();
builder.Services.AddTransient<ICommandHandler<UpdateStudentCommand, bool>, UpdateStudentCommandHandler>();
builder.Services.AddTransient<ICommandHandler<DeleteStudentCommand, bool>, DeleteStudentCommandHandler>();
builder.Services.AddTransient<IQueryHandler<GetAllStudentsQuery, IEnumerable<Student>>, GetAllStudentsQueryHandler>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
