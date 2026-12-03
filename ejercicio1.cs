
//EJERCICIO 1 - COPIAR EN LA CLASE ARCHIVO

  // EJERCICIO 1: Crear archivo de elementos pares y frecuencias
        public void ParesFrecuencia(string NArch1,
                                    ref ArchSec A2, string NArch2,
                                    ref ArchSec A3, string NArch3)
        {
            int anterior, actual, frec;

            Abrir_Leer(NArch1);
            A2.Abrir_Grabar(NArch2);
            A3.Abrir_Grabar(NArch3);

            if (!VerifiFin())
            {
                anterior = Leer();
                frec = 1;

                while (!VerifiFin())
                {
                    actual = Leer();

                    if (actual == anterior)
                    {
                        frec++;
                    }
                    else
                    {
                        if (anterior % 2 == 0)
                        {
                            A2.Grabar(anterior);
                            A3.Grabar(frec);
                        }

                        anterior = actual;
                        frec = 1;
                    }
                }

                if (anterior % 2 == 0)
                {
                    A2.Grabar(anterior);
                    A3.Grabar(frec);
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
            string narch2 = saveFileDialog1.FileName;

            saveFileDialog1.ShowDialog();
            string narch3 = saveFileDialog1.FileName;

            A1.ParesFrecuencia(narch1, ref A2, narch2,
                              ref A3, narch3);

