class Program
{
    static void DistributionOfTasks(Hierarchy giver, Hierarchy receiver, string taskName, TypesOfWork group)
    {
        bool accept = receiver.Subordinates(giver, group);
        string answer;
        if (accept)
        {
            answer = "берёт задачу";
        }
        else
        {
            answer = "не берёт задачу";
        }
        Console.WriteLine($"От {giver.Name} дается задача «{taskName}» {receiver.Name} {answer}.");
    }
    static void Main()
    {
        Hierarchy timur = new Hierarchy("Тимур");
        Hierarchy rashid = new Hierarchy("Рашид", timur);       
        Hierarchy ilham = new Hierarchy("О Ильхам", timur);    
        Hierarchy lukas = new Hierarchy("Лукас", rashid);
        Hierarchy orkadiy = new Hierarchy("Оркадий", ilham);   
        Hierarchy volodya = new Hierarchy("Володя", ilham);    
        Hierarchy ilshat = new Hierarchy("Ильшат", orkadiy, TypesOfWork.SystemEngineers); 
        Hierarchy ivanych = new Hierarchy("Иваныч", ilshat, TypesOfWork.SystemEngineers);
        Hierarchy ilya = new Hierarchy("Илья", ilshat, TypesOfWork.SystemEngineers);
        Hierarchy vitia = new Hierarchy("Витя", ilshat, TypesOfWork.SystemEngineers);   
        Hierarchy zhenya = new Hierarchy("Женя", ilshat, TypesOfWork.SystemEngineers); 
        Hierarchy sergey = new Hierarchy("Сергей", orkadiy, TypesOfWork.Developers);  
        Hierarchy lyaysan = new Hierarchy("Ляйсан", sergey, TypesOfWork.Developers);
        Hierarchy marat = new Hierarchy("Марат", lyaysan, TypesOfWork.Developers);
        Hierarchy dina = new Hierarchy("Дина", lyaysan, TypesOfWork.Developers);
        Hierarchy ildar = new Hierarchy("Ильдар", lyaysan, TypesOfWork.Developers);     
        Hierarchy anton = new Hierarchy("Антон", lyaysan, TypesOfWork.Developers);
        DistributionOfTasks(timur, rashid, "Устроить корпоратив", TypesOfWork.BossesAndDirectors);
        DistributionOfTasks(lyaysan, ildar, "Помочь Рашиду", TypesOfWork.Developers);
        DistributionOfTasks(volodya, ilya, "Связаться с тамадой", TypesOfWork.SystemEngineers);
        DistributionOfTasks(sergey, lyaysan, "Найти диджея", TypesOfWork.Developers);
        DistributionOfTasks(lukas, ilshat, "Создать онлайн приглашения", TypesOfWork.SystemEngineers);
        DistributionOfTasks(ilshat, zhenya, "Найти площадку", TypesOfWork.SystemEngineers);
    }
}


