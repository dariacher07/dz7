class Hierarchy
{
    public string name;
    public Hierarchy? leader;
    public TypesOfWork group;
    public string Name { get; set; }
    public Hierarchy Leader { get; set; }
    public TypesOfWork? Group { get; set; }
    public Hierarchy(string name, Hierarchy? leader = null, TypesOfWork? group = null)
    {
        Name = name;
        Leader = leader;
        Group = group;
    }
    public bool GangLeader(Hierarchy supervisor) // проверяем подчиненных и руководителей
    {
        if (Leader == null)
        {
            return false;
        }
        if (Leader == supervisor)
        {
            return true;
        }
        else
        {
            return Leader.GangLeader(supervisor);
        }
    }
    public bool Subordinates(Hierarchy giver, TypesOfWork receiving) // можно брать задачу или нет?
    {
        bool worker;

        if (Group == null) // если нет группы значит это начальник/директор и тд
        {
            worker = (receiving == TypesOfWork.BossesAndDirectors);
        }
        else
        {
            worker = (Group == receiving);
        }
        bool giving = GangLeader(giver); //проверяем отношение между начальником и подчиненным 
        return worker && giving;
    }
}
