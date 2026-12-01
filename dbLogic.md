In schema picklists avem tabelele care vor fi folosite pe post de nomenclatoare in aplicatie. De exemplu unde avem coloana id_z_project_status, vom afisa in picklist in interfata valorile din coloana definition, dar in tabela vom salva pe coloana id_z_project_status valorea corespunzatoare din campul id.

In schema planner avem tabelele de aplicatie. 
Coloana is_active se comporta ca o coloana ce marcheaza daca inregistrarea curenta este stearsa sau nu. Nu exista in aplicatie stergere definitiva, ci doar update pe coloana cu is_active=0 in cazul unui stergeri.
Coloanele de audit : created_by,modified_by,created_at,modified_at se vor actualiza automat la fiecare creare/inregistrare de rand nou. Created_by si modified_by o sa fie de fapt id-ul userului din tabela users.

Tabela meetings are atat id_client cat si id_project pentru ca pot avea un meeting cu clientul care nu tine de un proiect anume cat si un meeting pentru discutii legate de un proiect anume.