class Program
{
    static void Main(string[] args)
    {
        Hero player1 = new Hero(nome: "Strange", hp: 400, atk: 65, def: 40, chanceCrit: 50, danoCrit: 150);
        Enemy inimigo1 = new Enemy(nome: "Dormammu", hp: 900, atk: 25, def: 65, chanceCrit: 30, danoCrit: 125);


        bool turnoHeroi = true;

        do
        {
            if (player1.hp <= 0 || inimigo1.hp <= 0)
            {
                Console.WriteLine($"{(player1.hp <= 0 ? inimigo1.nome + " venceu o jogo!" : inimigo1.hp <= 0 ? player1.nome + " venceu o jogo!" : "Empate!")}");
                break;
            }

            if (turnoHeroi)
            {
                player1.Atacar(inimigo1);
                turnoHeroi = false;
                Thread.Sleep(800);
            }
            else
            {
                inimigo1.Atacar(player1);
                turnoHeroi = true;
                Thread.Sleep(800);
            }
        } while (true);
    }
}
class Hero
{
    public string nome {get; private set;}
    public int hp {get; private set;}
    public int hpMax {get; private set;}
    public int atk {get; private set;}
    public int def {get; private set;}
    public int chanceCrit {get; private set;}
    public int danoCrit {get; private set;}
    public static Random random = new Random();
    public Hero(string nome, int hp, int atk, int def, int chanceCrit, int danoCrit)
    {
        this.nome = nome;
        this.hp = hp;
        hpMax = hp;
        this.def = def;
        this.atk = atk;
        this.chanceCrit = chanceCrit;
        this.danoCrit = danoCrit;
    }

    public void Atacar(Enemy inimigo)
    {
        int crit = random.Next(0, 101);
        int dmg;
        int hpAnterior = inimigo.hp;

        if (crit >= chanceCrit)
        {
            dmg = atk + (atk * (danoCrit / 100));
            inimigo.ReceberDano(dmg);
            Console.WriteLine($"{nome} realizou um ataque crítico contra {inimigo.nome}! \nHP de {inimigo.nome}: ({hpAnterior}/{inimigo.hpMax}) >>>>> ({inimigo.hp}/{inimigo.hpMax})\n");
        }
        else
        {
            inimigo.ReceberDano(atk);
            Console.WriteLine($"{nome} realizou um ataque contra {inimigo.nome}! \nHP de {inimigo.nome}: ({hpAnterior}/{inimigo.hpMax}) >>>>> ({inimigo.hp}/{inimigo.hpMax})\n");
        }
    }

    public void ReceberDano(int dano)
    {
        hp -= dano - (def * (def / 100));
    }
}

class Enemy
{
    public string nome {get; private set;}
    public int hp {get; private set;}
    public int hpMax {get; private set;}
    public int atk {get; private set;}
    public int def {get; private set;}
    public int chanceCrit {get; private set;}
    public int danoCrit {get; private set;}
    public static Random random = new Random();
    public Enemy(string nome, int hp, int atk, int def, int chanceCrit, int danoCrit)
    {
        this.nome = nome;
        this.hp = hp;
        hpMax = hp;
        this.def = def;
        this.atk = atk;
        this.chanceCrit = chanceCrit;
        this.danoCrit = danoCrit;
    }

    public void Atacar(Hero heroi)
    {
        int crit = random.Next(0, 101);
        int dmg;
        int hpAnterior = heroi.hp;

        if (crit >= chanceCrit)
        {
            dmg = atk + (atk * (danoCrit / 100));
            heroi.ReceberDano(dmg);
            Console.WriteLine($"{nome} realizou um ataque crítico contra {heroi.nome}! \nHP de {heroi.nome}: ({hpAnterior}/{heroi.hpMax}) >>>>> ({heroi.hp}/{heroi.hpMax})\n");
        }
        else
        {
            heroi.ReceberDano(atk);
            Console.WriteLine($"{nome} realizou um ataque contra {heroi.nome}! \nHP de {heroi.nome}: ({hpAnterior}/{heroi.hpMax}) >>>>> ({heroi.hp}/{heroi.hpMax})\n");
        }
    }

    public void ReceberDano(int dano)
    {
        hp -= dano - (def * (def / 100));
    }
}