using Spectre.Console;

decimal monto = AnsiConsole.Ask<decimal>
    ("ingresa el monto");

decimal tasaAnual = AnsiConsole.Ask<decimal>
    ("cual es la tasa anual (%):");

int meses = AnsiConsole.Ask<int>
    ("plazo en meses:");

decimal tasaMensual =
    tasaAnual / 100 / 12;

decimal cuotas =
    monto * (tasaMensual *(decimal) Math.Pow ((double) (1+ tasaMensual),meses)) / ((decimal)Math.Pow((double)(1 + tasaMensual), meses) - 1);

var tabla = new Table();

tabla.AddColumn("Mes");
tabla.AddColumn("Cuota");
tabla.AddColumn("Interés");
tabla.AddColumn("Capital");
tabla.AddColumn("Saldo");

decimal saldo = monto;

for (int Mes = 1; Mes <= meses; Mes++)
{


    decimal interes =
        saldo * tasaMensual;


    decimal capital =
        cuotas - interes;

    saldo -= capital;
    

    tabla.AddRow(
        Mes.ToString(),
        cuotas.ToString("C"),
        interes.ToString("C"),
        capital.ToString("C"),
        saldo.ToString("C")
        );
}   


AnsiConsole.Write(tabla);
