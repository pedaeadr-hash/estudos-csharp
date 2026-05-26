using System;
using System.Collections.Generic; // Necessário para a Lista
using System.Threading;           // Necessário para o Thread.Sleep

public class OrdemServico // Classe para o objeto. Public para permitir que o sistema possa ver e usar essa classe.
{
    public int Id { get; set; } // get para permitir que o sistema consiga ler o que está guardado e set para inserir informações.
    public String NomeColaborador { get; set; }
    public String NomeCliente { get; set; }
    public String Problema { get; set; }
    public String Solucao { get; set; }
    public String EquipamentoCliente { get; set; }
    public String StatusOrdem { get; set; }
    public String DataServico { get; set; }
}

class Program
{
    static void Main()
    {
        List<OrdemServico> ListOS = new List<OrdemServico>(); 
        int CountId = 1;
        String Continuar = "OK";
        
        while (Continuar == "OK")
        {
            // AQUI SERIA O SISTEMA DE CADASTRAMENTO DE ORDEM DE SERVIÇO.
            int ID = CountId++;    // Com isso, toda vez que o while for true, o ID aumenta, cadastrando em ordem.
            
            Console.WriteLine("Olá, seja bem-vindo ao OS, Sistema de Ordem de Serviços.");
            Console.WriteLine("O sistema está carregando. Assim que estiver pronto, você pode iniciar o cadastro...");
            Thread.Sleep(4000); // Método de timeSleep para melhor interatividade.
            
            Console.Clear();
            Console.WriteLine("Sistema carregado.");
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual seria o nome do registrador?");
            string NR = Console.ReadLine().ToUpper();
            if (NR == ""){
                NR = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual seria o nome do cliente?");
            string NC = Console.ReadLine().ToUpper();
            if (NC == ""){
                NC = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual seria o problema?");
            string PR = Console.ReadLine().ToUpper();
            if (PR == ""){
                PR = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual seria a solução?");
            string SL = Console.ReadLine().ToUpper();
            if (SL == ""){
                SL = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual o equipamento do cliente?");
            string EQ = Console.ReadLine().ToUpper();
            if (EQ == ""){
                EQ = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual o status do serviço? PENDENTE/FINALIZADO/ANÁLISE");
            string ST = Console.ReadLine().ToUpper();
            if (ST == ""){
                ST = "NÃO INFORMADO";
            }
            Thread.Sleep(2000);
            
            Console.Clear();
            Console.WriteLine("Qual seria a data da criação desse serviço?");
            string DS = Console.ReadLine().ToUpper();
            if (DS == ""){
                DS = "NÃO INFORMADO";
            }

            OrdemServico os = new OrdemServico();

            os.Id = ID;
            os.NomeColaborador = NR;
            os.NomeCliente = NC;
            os.Problema = PR;
            os.Solucao = SL;
            os.EquipamentoCliente = EQ;
            os.StatusOrdem = ST;
            os.DataServico = DS;

            ListOS.Add(os);
            
            Console.WriteLine("Serviço cadastrado com sucesso!!!");
            Thread.Sleep(4000);
            Console.WriteLine($"{ID} chamados registrados.");
            Console.WriteLine("Deseja realizar outro cadastro? S/N");
            
            string pergunta = Console.ReadLine().ToUpper();
            if (pergunta == "S")
            {
                Continuar = "OK";
            } 
            else if (pergunta == "N")
            {
                Continuar = "N";
            } 
            else 
            {
                Console.WriteLine("Desculpa, não consegui entender. O sistema será reiniciado, até mais.");
                Continuar = "N";
            }
        }
        
        foreach (OrdemServico os in ListOS)
        {
            Console.WriteLine($"ID : {os.Id}");
            Console.WriteLine($"NOME COLABORADOR : {os.NomeColaborador}");
            Console.WriteLine($"NOME CLIENTE : {os.NomeCliente}");
            Console.WriteLine($"PROBLEMA : {os.Problema}");
            Console.WriteLine($"SOLUÇÃO : {os.Solucao}");
            Console.WriteLine($"EQUIPAMENTO REPARADO: {os.EquipamentoCliente}");
            Console.WriteLine($"STATUS DO SERVIÇO: {os.StatusOrdem}");
            Console.WriteLine($"DATA DO SERVIÇO REGISTRADO : {os.DataServico}");
            Console.WriteLine("-------------------------------------------");
        }
    }
}