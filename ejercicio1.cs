
//EJERCICIO 1 - COPIAR EN LA CLASE ARCHIVO

  public void Ejer1EXAMEN(string NArch1, string NArchU, string NArchR,
                          ref ArchSec A2, ref ArchSec A3)
        {
            int anterior, actual;
            int cont, i;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArchU);
            A3.Abrir_Grabar(NArchR);

            if (!VerifiFin())
            {
                anterior = Leer();
                cont = 1;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        cont++;
                    }
                    else
                    {
                        if (cont == 1)
                            A2.Grabar(anterior);
                        else
                        {
                            for (i = 1; i <= cont; i++)
                                A3.Grabar(anterior);
                        }

                        anterior = actual;
                        cont = 1;
                    }
                }

                if (cont == 1)
                    A2.Grabar(anterior);
                else
                {
                    for (i = 1; i <= cont; i++)
                        A3.Grabar(anterior);
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Grabar();
            A3.Cerrar_Grabar();
        }


// LLAMADA - COPIAR EN LA CLASE FORM1.CS

            openFileDialog1.ShowDialog();
            string narch1 = openFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narchU = saveFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narchR = saveFileDialog1.FileName;

            A1.Ejer1EXAMEN(narch1, narchU, narchR, ref A2, ref A3);

