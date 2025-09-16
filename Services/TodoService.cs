using TodoApi.Models;

namespace TodoApi.Services
{
    public class TodoService
    {

        // Nossa "tabela" de tarefas em memória
        private readonly List<TodoItem> _todos = new();
        private int _nextId = 1;

        // READ: Pega todas as tarefas
        public IEnumerable<TodoItem> GetAll() => _todos;

        // READ: Pega uma tarefa pelo Id
        public TodoItem? GetById(long id) => _todos.FirstOrDefault(t => t.Id == id);


        // CREATE: Adiciona uma nova tarefa
        public TodoItem Create(TodoItem newTodo)
        {
            // Atribui o próximo ID disponível e depois incrementa o contador
            newTodo.Id = _nextId++;

            // Adiciona o novo item à lista em memória
            _todos.Add(newTodo);

            // Retorna o item que acabou de ser criado (com o novo ID)
            return newTodo;
        }
        // UPDATE: Altera uma tarefa existente (seu método Update estava nomeado como Create)

        public void Update(TodoItem todo)
        {

            var index = _todos.FindIndex(t => t.Id == todo.Id);
            if (index != -1)
            {
                _todos[index] = todo;
            }
        }
        //Delete: Deleta uma tarefa
        public void Delete(long id)
        {
            var todo = GetById(id);
            if (todo is not null)
            {
                _todos.Remove(todo);
            }
        }

        internal void DeleteById(long id)
        {
            throw new NotImplementedException();
        }
    }
}
