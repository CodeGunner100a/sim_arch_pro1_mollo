//EJERCICIO 1 - COPIAR EN LA CLASE ARCHIVO

        // EJERCICIO 2: Unir cuatro archivos ordenados
        public void UnionCuatro(string NArch1,
                                ref ArchSec A2, string NArch2,
                                ref ArchSec A3, string NArch3,
                                ref ArchSec A4, string NArch4,
                                ref ArchSec A5, string NArch5)
        {
            int d1 = 0, d2 = 0, d3 = 0, d4 = 0;
            int menor;

            bool b1 = false, b2 = false, b3 = false, b4 = false;

            Abrir_Leer(NArch1);
            A2.Abrir_Leer(NArch2);
            A3.Abrir_Leer(NArch3);
            A4.Abrir_Leer(NArch4);
            A5.Abrir_Grabar(NArch5);

            while (true)
            {
                if (!b1 && !VerifiFin())
                {
                    d1 = Leer();
                    b1 = true;
                }

                if (!b2 && !A2.VerifiFin())
                {
                    d2 = A2.Leer();
                    b2 = true;
                }

                if (!b3 && !A3.VerifiFin())
                {
                    d3 = A3.Leer();
                    b3 = true;
                }

                if (!b4 && !A4.VerifiFin())
                {
                    d4 = A4.Leer();
                    b4 = true;
                }

                if (!b1 && !b2 && !b3 && !b4)
                    break;

                if (b1)
                    menor = d1;
                else if (b2)
                    menor = d2;
                else if (b3)
                    menor = d3;
                else
                    menor = d4;

                if (b2 && d2 < menor)
                    menor = d2;

                if (b3 && d3 < menor)
                    menor = d3;

                if (b4 && d4 < menor)
                    menor = d4;

                if (b1 && d1 == menor)
                {
                    A5.Grabar(d1);
                    b1 = false;
                }
                else if (b2 && d2 == menor)
                {
                    A5.Grabar(d2);
                    b2 = false;
                }
                else if (b3 && d3 == menor)
                {
                    A5.Grabar(d3);
                    b3 = false;
                }
                else if (b4 && d4 == menor)
                {
                    A5.Grabar(d4);
                    b4 = false;
                }
            }

            Cerrar_Leer();
            A2.Cerrar_Leer();
            A3.Cerrar_Leer();
            A4.Cerrar_Leer();
            A5.Cerrar_Grabar();
        }

// LLAMADA - COPIAR EN LA CLASE FORM1.CS
 OpenFileDialog abrir3 = new OpenFileDialog();
            OpenFileDialog abrir4 = new OpenFileDialog();

            openFileDialog1.ShowDialog();
            string n1 = openFileDialog1.FileName;

            openFileDialog2.ShowDialog();
            string n2 = openFileDialog2.FileName;

            abrir3.ShowDialog();
            string n3 = abrir3.FileName;

            abrir4.ShowDialog();
            string n4 = abrir4.FileName;

            saveFileDialog1.ShowDialog();
            string n5 = saveFileDialog1.FileName;

            A1.UnionCuatro(n1, ref A2, n2,
                           ref A3, n3, ref A4, n4,
                           ref A5, n5);
