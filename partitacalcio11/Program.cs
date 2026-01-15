

namespace partitacalcio11
{
	internal class Program
	{
		static void sostituzione(int[] titolari, int[] riserve, ref int numSost, int squadra)// funzione sostituzione	
		{
			if (numSost >= 5)
			{
				return;
			}

			// Trova il titolare con forza più bassa
			int indicePeggiorTitolare = 0;
			for (int i = 1; i < titolari.Length; i++)
			{
				if (titolari[i] < titolari[indicePeggiorTitolare])
				{
					indicePeggiorTitolare = i;
				}
			}

			// Trova la riserva con forza più alta
			int indiceMigliorRiserva = 0;
			for (int i = 1; i < riserve.Length; i++)
			{
				if (riserve[i] > riserve[indiceMigliorRiserva])
				{
					indiceMigliorRiserva = i;
				}
			}

			// Scambio dei valori di forza
			int temp = titolari[indicePeggiorTitolare];
			titolari[indicePeggiorTitolare] = riserve[indiceMigliorRiserva];
			riserve[indiceMigliorRiserva] = temp;

			numSost++;

			Console.WriteLine
				(
				"Sostituzione squadra " + squadra +
				" (n " + numSost + ")  entra riserva " + indiceMigliorRiserva +
				"  esce titolare " + indicePeggiorTitolare 
				);
		}
		static void infortunio(int[] titolari, Random rnd) // funzione infortunio casuale
		{
			int giocatore = rnd.Next(0, titolari.Length);
			int danno = rnd.Next(15, 21);

			titolari[giocatore] = titolari[giocatore] - danno;

			if (titolari[giocatore] < 0)
			{
				titolari[giocatore] = 0;
			}

			Console.WriteLine(" Infortunio! Un titolare perde " + danno + " forza");
		}
		static void cartellinorosso( int[] titolari1,Random rnd) // evento raro  cartellino rosso
		{
			bool giocatoreRosso = true;
			int giocatoreEspulso = rnd.Next(0, titolari1.Length);
			if (giocatoreRosso == true) 
			{
				titolari1[giocatoreEspulso] = 0;
			}

		}
		static void calofisico(int[] titolari)// funzione calo fisico
		{
			for (int i = 0; i < titolari.Length; i++)// ciclo per tutti i titolari
			{
				titolari[i] = titolari[i] - 5;

				if (titolari[i] < 0)
				{
					titolari[i] = 0;
				}
			}

			Console.WriteLine(" Calo fisico, Tutti i titolari perdono 5 forza");
		}
		static void cartellinogiallo(int[] titolari1, int[]giocatoreammonito12,Random rnd)// funzione cartellino giallo
		{
			int giocatoreammonito= rnd.Next(0, titolari1.Length);// random giocatore ammonito da 0 a titolari.Length

			if (giocatoreammonito12[giocatoreammonito]>0)// controllo se il giocatore e' gia' stato ammonito con array giocatoreammonito12 che e diverso per ogni squadra
			{
				Console.WriteLine(" un giocatore ha ricevuto un cartellino rosso ed e' stato espulso" + titolari1[giocatoreammonito]);
				titolari1[giocatoreammonito] = 0; // diminuzione valore espulso
			}
			else
			{
				Console.WriteLine(" un giocatore ha ricevuto un cartellino giallo" +  titolari1[giocatoreammonito]);
				titolari1[giocatoreammonito] = titolari1[giocatoreammonito] - 10; // diminuzione valore  ammonito
				giocatoreammonito12[giocatoreammonito] = giocatoreammonito12[giocatoreammonito] + 1; // aumento ammonizioni
			}

			
		}
		static int Sommasquadre( int[] valoreSquadra) // determinare valore squadra
		{
			int somma = 0;
			for (int i = 0; i < valoreSquadra.Length; i++)
			{
				somma = somma + valoreSquadra[i];// valore squadra somma dei valori giocatori
			}
			return somma;
		}
		static void golsquadra(int[] titolari, int[] riserve)// funzione gol squadra
		{
			for (int i = 0; i < titolari.Length; i++)
			{
				titolari[i] = titolari[i] + 5; // aumento valore titolari dopo gol

			}
			for (int i = 0; i < riserve.Length; i++)
			{
				riserve[i] = riserve[i] + 2; // aumento valore panchina dopo gol 
			}
		}
		static void giocatorititolari(int[] valoretit) // determinare valori giocatori titolari
		{
			Random rnd = new Random();
			for (int i = 0; i < valoretit.Length; i++)
			{
				valoretit[i] = rnd.Next(20, 100);
			}
		}

		static void giocatoririserva(int[] valoreris) // determinare valori giocatori in panchina
		{
			Random rnd = new Random();
			for (int i = 0; i < valoreris.Length; i++)
			{
				valoreris[i] = rnd.Next(10, 90);
			}
		}

		static void Main(string[] args)
		{
			Random rnd = new Random();
			int gol1 = 0, gol2 = 0;
			int sommsquadre = 0;

			Console.WriteLine("oggi simuleremo una partita di calcio");

		

			int[] titolari1 = new int[11]; // creazione array titolari squadra 1
			giocatorititolari(titolari1);

			int[] riserve1 = new int[5];// creazione array riserve squadra 1
			giocatoririserva(riserve1);

			int[] titolari2 = new int[11];// creazione array titolari squadra 2
			giocatorititolari(titolari2);

			int[] riserve2 = new int[5];// creazione array riserve squadra 2
			giocatoririserva(riserve2);

			int[] giocatoriammoniti1 = new int[11];
			int[] giocatoriammoniti2 = new int[11];


			int gialli1 = 0, gialli2 = 0, rossi1 = 0, rossi2 = 0, infortuni1 = 0, infortuni2 = 0;int ultimogolminuto = -1;// dichiarazione variabili

			int sostituzioni1 = 0;
			int sostituzioni2 = 0;
			int recupero = rnd.Next(1, 6);

			double valore1, valore2;

			for (int i = 0; i <= 90 + recupero; i++) // scorrimento partita
			{
				valore1 = Sommasquadre(titolari1);// calcolo valore squadra 1 ogni minuto
				valore2 = Sommasquadre( titolari2);// calcolo valore squadra 2 ogni minuto

				int probabilitasostituzione = rnd.Next(0, 101);// probabilita sostituzione
				double probabilitagol = valore1 / sommsquadre * 100;// probabilita gol squadra 
				int probabilitaRosso=rnd.Next(0, 1001);// probabilita cartellino rosso
				int probabilitagiallo = rnd.Next(0, 101);// probabilita cartellino giallo
				int probabilitaGG = rnd.Next(0, 101);// probabilita gol generica
				int probabilita = rnd.Next(0, 101);// probabilita gol o no gol
				int probabilitainfortunio = rnd.Next(0, 101);// probabilita infortunio
				int probabilitaRigore = rnd.Next(0, 1000);// probabilita rigore
				int probabilitaPunizione = rnd.Next(0, 500);// probabilita punizione


				if (probabilita >= 2)
				{
					Console.WriteLine($"minuto {i}: nessun goal");
				}
				else
				{
					if (probabilitaGG < probabilitagol)// gol squadra 1
					{
						Console.WriteLine($"minuto {i}: goal squadra 1");
						gol1++;
						Console.WriteLine("la tua squadra ha fatto gol quindi i titolari guadagnano +5 sulla forza e i panchinari +2");
						golsquadra(titolari1, riserve1);
						Sommasquadre( titolari1);
						ultimogolminuto = i;

					}
					else// gol squadra 2
					{
						Console.WriteLine($"minuto {i}: goal squadra 2");
						gol2++;
						golsquadra(titolari2, riserve2);
						Console.WriteLine("la tua squadra ha fatto gol quindi i titolari guadagnano +5 sulla forza e i panchinari +2");
						Sommasquadre( titolari2);
						ultimogolminuto= i;

					}
				}
				if (probabilitaRigore < 2) // molto raro
				{
					if (rnd.Next(0, 2) == 0)// rigore squadra 1
					{
						Console.WriteLine($"minuto {i}: RIGORE per la squadra 1");
						if (rnd.Next(0, 100) < 75) // 75% di segnare
						{
							Console.WriteLine("Rigore segnato!");
							gol1++;
							golsquadra(titolari1, riserve1);
							ultimogolminuto = i;
						}
						else // 25% di sbagliare
						{
							Console.WriteLine("Rigore sbagliato!");
						}
					}
					else// rigore squadra 2
					{
						Console.WriteLine($"minuto {i}: RIGORE per la squadra 2");
						if (rnd.Next(0, 100) < 75)
						{
							Console.WriteLine("Rigore segnato!");
							gol2++;
							golsquadra(titolari2, riserve2);
							ultimogolminuto = i;
						}
						else
						{
							Console.WriteLine("Rigore sbagliato!");
						}
					}
				}
				if (probabilitaPunizione < 3)
				{
					if (rnd.Next(0, 2) == 0)// punizione squadra 1
					{
						Console.WriteLine($"minuto {i}: punizione pericolosa squadra 1");
						if (rnd.Next(0, 100) < 30) // 30% di segnare
						{
							Console.WriteLine("Punizione in gol!");
							gol1++;
							golsquadra(titolari1, riserve1);
							ultimogolminuto = i;
						}
						else
						{
							Console.WriteLine("punizione sbagliata");
						}
					}
					else // punizione squadra 2
					{
						Console.WriteLine($"minuto {i}: punizione pericolosa squadra 2");
						if (rnd.Next(0, 100) < 30)
						{
							Console.WriteLine("Punizione in gol!");
							gol2++;
							golsquadra(titolari2, riserve2);
							ultimogolminuto = i;
						}
						else 
						{
							Console.WriteLine("punizione sbagliata");
						}
					}
				}

				if (probabilitagiallo<5)
				{
					if(rnd.Next(0,2)==0) // cartellino giallo squadra 1
					{
						Console.WriteLine($"minuto {i}: ammonizione squadra 1");
						cartellinogiallo(titolari1, giocatoriammoniti1, rnd);
						Sommasquadre( titolari1);
						Console.WriteLine("ora la tua squadra 1 ha un valore di " + valore1);
						gialli1++;
					}
					else // cartellino giallo squadra 2
					{
						Console.WriteLine($"minuto {i}: ammonizione squadra 2");
						cartellinogiallo(titolari2, giocatoriammoniti2, rnd);
						Sommasquadre( titolari2);
						Console.WriteLine("ora la tua squadra 2 ha un valore di " + valore2);
						gialli2++;
					}
				}
				if (probabilitaRosso < 2) 
				{

					if (rnd.Next(0, 2) == 0)// cartellino rosso squadra 1
					{
						Console.WriteLine($"minuto {i}: espulso squadra 1");
						cartellinorosso(  titolari1, rnd);
						Console.WriteLine("ora la tua squadra 1 ha un valore di " + valore1);
						rossi1++;

					}
					else // cartellino rosso squadra 2
					{
						Console.WriteLine($"minuto {i}: espulso squadra 2");
						cartellinorosso( titolari2, rnd);
						Console.WriteLine("ora la tua squadra 2  ha un valore di " + valore2);
						rossi2++;
					}
				}
				if (probabilitainfortunio < 1)
				{
					if (rnd.Next(0, 2) == 0)// infortunio squadra 1
					{
						Console.WriteLine($"minuto {i}: infortunio squadra 1");
						infortunio(titolari1, rnd);
						infortuni1++;
					}
					else// infortunio squadra 2
					{
						Console.WriteLine($"minuto {i}: infortunio squadra 2");
						infortunio(titolari2, rnd);
						infortuni2++;
					}
				}

				if (probabilitasostituzione < 10)
				{
					if (rnd.Next(0, 2) == 0)// sostituzione squadra 1
					{
						sostituzione(titolari1, riserve1, ref sostituzioni1, 1);
					}
					else// sostituzione squadra 2
					{
						sostituzione(titolari2, riserve2, ref sostituzioni2, 2);
					}
				}

				if (probabilitainfortunio >= 1 && probabilitainfortunio < 6)
				{
					if (rnd.Next(0, 2) == 0) // calo fisico squadra 1
					{
						Console.WriteLine($"minuto {i}: calo fisico squadra 1");
						calofisico(titolari1);
					}
					else // calo fisico squadra 2
					{
						Console.WriteLine($"minuto {i}: calo fisico squadra 2");
						calofisico(titolari2);
					}
				}


			}
			int potenzaFinale1 = Sommasquadre(titolari1);
			int potenzaFinale2 = Sommasquadre(titolari2);

			// calcolo vincitore e stampo il riepilogo finale

			Console.WriteLine("===== RIEPILOGO FINALE =====");

			Console.WriteLine("Risultato finale: Squadra 1 " + gol1 + " - " + gol2 + " Squadra 2");
			Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------------");
			Console.WriteLine("Squadra 1:");
			Console.WriteLine("Gol: " + gol1);
			Console.WriteLine("Cartellini gialli: " + gialli1);
			Console.WriteLine("Cartellini rossi: " + rossi1);
			Console.WriteLine("Sostituzioni: " + sostituzioni1);
			Console.WriteLine("Infortuni: " + infortuni1);
			Console.WriteLine("Potenza finale: " + potenzaFinale1);
			Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------------");
			Console.WriteLine("Squadra 2:");
			Console.WriteLine("Gol: " + gol2);
			Console.WriteLine("Cartellini gialli: " + gialli2);
			Console.WriteLine("Cartellini rossi: " + rossi2);
			Console.WriteLine("Sostituzioni: " + sostituzioni2);
			Console.WriteLine("Infortuni: " + infortuni2);
			Console.WriteLine("Potenza finale: " + potenzaFinale2);
			Console.WriteLine("--------------------------------------------------------------------------------------------------------------------------------------------");
			if (ultimogolminuto != -1)
			{
				Console.WriteLine("Ultimo gol segnato al minuto: " + ultimogolminuto);
			}
			else
			{
				Console.WriteLine("Nessun gol segnato nella partita");
			}
		}
	}
}
