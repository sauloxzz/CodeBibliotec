namespace CodeBiliotec.ViewModels
{
        public class CategoriaResponseDto
        {
            public int IdCategoria { get; set; }
            public string Nome { get; set; } 
            public List<string>IdLivros{ get; set; } = new List <string>();
    }

}
