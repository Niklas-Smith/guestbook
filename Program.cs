using System;
using static System.Console;
// moment3 c# av Niklas Smith, nism2400, 2025-11-02
// Har använt mig av lärarens exempelupggift carstore.
namespace guestbook
{

    class Program
    {

        static void Main(string[] args)
        {

            GuestBookPost guestbookInfo = new GuestBookPost();

            int i = 0;

            while (true)
            {
              // rensar 
                Clear();
                // gör att curser blir dold.
                CursorVisible = false;
                WriteLine("Guestbook");
              // skriver ut dom här alternativen när kör programet 
                WriteLine("1. Gör ett inlägg");
                WriteLine("2. ta bort inlägg(index)");
                WriteLine("X. avlsutar");

// forech loop för att skriva ut alla Posts sparade i json
                i = 0;
                foreach (Post post in guestbookInfo.getPost())
                {
                    WriteLine("[" + i++ + "] Inlägget: " + post.Posts);

                }


// forech loop för att skriva ut alla Person sparade i json
                i = 0;
                foreach (Post post in guestbookInfo.getPost())
                {
                    WriteLine("[" + i++ + "] Skrivet av: " + post.Person);

                }
// kollar vilken knapp man trycker på för att välja alternativ (1,2 och x)
                int switchi = (int)ReadKey(true).Key;
                switch (switchi)
                {
                    case '1':
                            // gör att curser syns.
                        CursorVisible = true;

                      
                        Write("Ditt meddelande:     ");
                        string? postInput = ReadLine();
                      
                      // while loop för att göra så att meddelandet inte kan vara tomt 
                        while (String.IsNullOrEmpty(postInput))
                        {

                            Write("Meddelande kan inte vara tomt:   ");
                            postInput = ReadLine();
                        }
                         
                        Write("Skriv ditt namn:     ");
                        string? personInput = ReadLine();
                       // while loop för att göra så att personen som skrivit meddelandet inte kan vara tomt. 
                        while (String.IsNullOrEmpty(personInput))
                        {

                            Write("Namnet kan inte vara tomt:    ");
                            personInput = ReadLine();
                        }
                             // spara vad som skrivit (i båda fälten) till json filen.
                        guestbookInfo.newPost(postInput, personInput);

                        break;
                    case '2':
                         // gör att curser syns.
                        CursorVisible = true;
                        Write("vilket index vill du tar bort: ");
                        string? index = ReadLine();
                        // gör att man kan ta bort meddelande beroende på index
                        if (!String.IsNullOrEmpty(index))
                            try
                            {
                                guestbookInfo.removePost(Convert.ToInt32(index));


                            }
                            catch (Exception)
                            {
                                WriteLine("index finns inte");
                                WriteLine("tryck knapp för fortsätta");
                                ReadKey();

                            }
                        break;
                    case 88:
                      // gör så att man med x kan avsluta programet 
                        Environment.Exit(0);
                        break;


                }


            }



        }

    }


}


