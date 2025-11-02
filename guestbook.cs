using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq.Expressions;
using System.Runtime.InteropServices;
using System.Text.Json;
// moment3 c# av Niklas Smith, nism2400, 2025-11-02
// Har använt mig av lärarens exempelupggift carstore.

namespace guestbook
{               // skapar en class  GuestBookPost
    public class GuestBookPost

    {                // skapar en variabel (josnFile) som innehåller guestbook.json  
        private string josnFile = @"guestbook.json";


        // skapar en list med Post.
        private List<Post> guestbook = new List<Post>();


        public GuestBookPost()
        {

            // kollar om josnFile finns och om det gör det. Läs in vad som finns i list Post som sedans görs om från json format.
            if (File.Exists(josnFile) == true)
            {
                string json = File.ReadAllText(josnFile);
                guestbook = JsonSerializer.Deserialize<List<Post>>(json)!;

            }


        }

        // metod för att använda mitt get, set från post class (Posts = addpost , Person = addperson ) sen spara till json fil med hjälp av marshal()
        public Post newPost(string addPost, string addPerson)
        {
            Post obj = new Post();
            obj.Posts = addPost;
            obj.Person = addPerson;
            guestbook.Add(obj);
            marshal();
            return obj;



        }



        // metod för att ta bort en post och sedan spara till marshal med hjälp av index
        public int removePost(int index)
        {
            guestbook.RemoveAt(index);
            marshal();
            return index;


        }
        // metod för att hämta in post
        public List<Post> getPost()
        {
            return guestbook;

        }
        // metod som gör att man kan spara till json fil.
        private void marshal()
        {

            var json = JsonSerializer.Serialize(guestbook);
            File.WriteAllText(josnFile, json);

        }




    }




}