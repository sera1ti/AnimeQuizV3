namespace AnimeQuizMAUI.Models;

public static class QuizData
{
    // ══════════════════════════════════════════════════════
    //  25 ПЕРСОНАЖЕЙ
    // ══════════════════════════════════════════════════════
    public static List<Character> Characters { get; } = new()
    {
        new Character
        {
            Id = "naruto", Name = "Наруто Удзумаки", AnimeName = "Naruto / Boruto",
            ImageUrl = "char_naruto.jpg", AccentColor = "#F97316",
            Description = "Ты — неудержимая сила воли. Никогда не сдаёшься, идёшь напролом и веришь в каждого человека, даже в врага. Твой путь — это путь сердца.",
            Traits = new() { "Упорный", "Оптимист", "Защитник", "Азартный" }
        },
        new Character
        {
            Id = "light", Name = "Лайт Ягами", AnimeName = "Тетрадь смерти",
            ImageUrl = "char_light.jpg", AccentColor = "#6366F1",
            Description = "Ты — интеллектуал с непреклонной волей. Видишь мир через призму справедливости и убеждён, что знаешь как его исправить. Идеальный стратег.",
            Traits = new() { "Стратег", "Харизматик", "Перфекционист", "Решительный" }
        },
        new Character
        {
            Id = "mikasa", Name = "Микаса Акерман", AnimeName = "Атака Титанов",
            ImageUrl = "char_mikasa.jpg", AccentColor = "#E11D48",
            Description = "Ты — молчаливая сила. Верный до конца, сдержанный снаружи, но с огнём внутри. Твои действия говорят громче слов.",
            Traits = new() { "Преданный", "Сдержанный", "Сильный", "Защитник" }
        },
        new Character
        {
            Id = "goku", Name = "Сон Гоку", AnimeName = "Dragon Ball Z / Super",
            ImageUrl = "char_goku.jpg", AccentColor = "#FACC15",
            Description = "Ты — вечный боец, чьё сердце так же велико, как сила. Каждая битва — праздник, каждый соперник — повод стать лучше.",
            Traits = new() { "Сильный", "Наивный", "Боец", "Жизнерадостный" }
        },
        new Character
        {
            Id = "levi", Name = "Леви Акерман", AnimeName = "Атака Титанов",
            ImageUrl = "char_levi.jpg", AccentColor = "#64748B",
            Description = "Ты немногословен, но каждое действие — хирургически точное. Внутри — тяжёлый груз, снаружи — холодная эффективность.",
            Traits = new() { "Хладнокровный", "Дисциплинированный", "Точный", "Одиночка" }
        },
        new Character
        {
            Id = "rem", Name = "Рем", AnimeName = "Re:Zero",
            ImageUrl = "char_rem.jpg", AccentColor = "#38BDF8",
            Description = "Ты — воплощение самоотверженности. Ставишь других выше себя, даришь тепло без условий. Внешне мягкий, но бесконечно сильный внутри.",
            Traits = new() { "Добрый", "Самоотверженный", "Нежный", "Верный" }
        },
        new Character
        {
            Id = "zoro", Name = "Ророноа Зоро", AnimeName = "Ван Пис",
            ImageUrl = "char_zoro.jpg", AccentColor = "#22C55E",
            Description = "Ты живёшь по собственному кодексу и никогда не изменяешь своей цели. Дисциплина и гордость — твоя основа. Для дружбы — готов на всё.",
            Traits = new() { "Целеустремлённый", "Гордый", "Надёжный", "Боец" }
        },
        new Character
        {
            Id = "zero2", Name = "Зеро Ту", AnimeName = "DARLING in the FranXX",
            ImageUrl = "char_zero2.jpg", AccentColor = "#F43F5E",
            Description = "Ты — дикий и свободный. Живёшь страстью, не боишься выделяться. Для тех, кого любишь, — готов перевернуть весь мир.",
            Traits = new() { "Страстный", "Свободный", "Дерзкий", "Преданный" }
        },
        new Character
        {
            Id = "itachi", Name = "Итачи Утиха", AnimeName = "Naruto Shippuden",
            ImageUrl = "char_itachi.jpg", AccentColor = "#7C3AED",
            Description = "Ты несёшь груз тайны в одиночку. Твои поступки кажутся жестокими снаружи, но за ними скрыта глубочайшая любовь и жертвенность.",
            Traits = new() { "Загадочный", "Жертвенный", "Холодный", "Мудрый" }
        },
        new Character
        {
            Id = "kakashi", Name = "Какаши Хатаке", AnimeName = "Naruto",
            ImageUrl = "char_kakashi.jpg", AccentColor = "#A3A3A3",
            Description = "Ты спокоен и опытен. Прячешь лицо за маской, но внутри — заботливый наставник, который никогда не бросит команду в беде.",
            Traits = new() { "Спокойный", "Мудрый", "Наставник", "Загадочный" }
        },
        new Character
        {
            Id = "erwin", Name = "Эрвин Смит", AnimeName = "Атака Титанов",
            ImageUrl = "char_erwin.jpg", AccentColor = "#D97706",
            Description = "Ты — рождённый лидер. Видишь большую картину там, где другие видят хаос. Ради великой цели готов принести любую жертву.",
            Traits = new() { "Лидер", "Стратег", "Бесстрашный", "Харизматик" }
        },
        new Character
        {
            Id = "tanjiro", Name = "Танджиро Камадо", AnimeName = "Demon Slayer",
            ImageUrl = "char_tanjiro.jpg", AccentColor = "#10B981",
            Description = "Ты — кроткий воин с добрым сердцем. Сочувствуешь даже врагам, но не отступаешь перед злом. Сила твоя рождается из любви к близким.",
            Traits = new() { "Добрый", "Упорный", "Сострадательный", "Преданный" }
        },
        new Character
        {
            Id = "nezuko", Name = "Незуко Камадо", AnimeName = "Demon Slayer",
            ImageUrl = "char_nezuko.jpg", AccentColor = "#FB7185",
            Description = "Ты — нежный и тихий, но когда нужно защитить дорогих — становишься непреодолимой силой. Молчание не значит слабость.",
            Traits = new() { "Тихий", "Защитник", "Нежный", "Стойкий" }
        },
        new Character
        {
            Id = "gojo", Name = "Сатору Годжо", AnimeName = "Jujutsu Kaisen",
            ImageUrl = "char_gojo.jpg", AccentColor = "#06B6D4",
            Description = "Ты самоуверен, харизматичен и знаешь, что ты лучший. Делаешь всё с улыбкой — даже самые опасные вещи выглядят в твоих руках как игра.",
            Traits = new() { "Самоуверенный", "Харизматик", "Сильнейший", "Весёлый" }
        },
        new Character
        {
            Id = "power", Name = "Пауэр", AnimeName = "Chainsaw Man",
            ImageUrl = "char_power.jpg", AccentColor = "#EF4444",
            Description = "Ты живёшь импульсами — шумный, хаотичный, но искренний до глубины души. Под грубой оболочкой скрывается существо, которое отчаянно хочет любви.",
            Traits = new() { "Хаотичный", "Честный", "Страстный", "Наивный" }
        },
        new Character
        {
            Id = "luffy", Name = "Манки Д. Луффи", AnimeName = "Ван Пис",
            ImageUrl = "char_luffy.jpg", AccentColor = "#EAB308",
            Description = "Ты живёшь свободой и не признаёшь границ. Твоя мечта огромна, и ты идёшь к ней со смехом. Ты магнит для людей — они сами хотят быть рядом с тобой.",
            Traits = new() { "Свободный", "Беззаботный", "Лидер", "Смелый" }
        },
        new Character
        {
            Id = "vegeta", Name = "Вегета", AnimeName = "Dragon Ball Z / Super",
            ImageUrl = "char_vegeta.jpg", AccentColor = "#8B5CF6",
            Description = "Ты горд и всегда стремишься быть лучшим. Не принимаешь помощь легко, но рядом с теми, кого уважаешь, — верен до конца.",
            Traits = new() { "Гордый", "Упорный", "Соперничающий", "Преданный" }
        },
        new Character
        {
            Id = "spike", Name = "Спайк Шпигель", AnimeName = "Cowboy Bebop",
            ImageUrl = "char_spike.jpg", AccentColor = "#0EA5E9",
            Description = "Ты безразличен к большинству вещей, но если что-то важно — идёшь до конца без оглядки. Живёшь одним днём, но прошлое тебя не отпускает.",
            Traits = new() { "Расслабленный", "Бесстрашный", "Меланхоличный", "Крутой" }
        },
        new Character
        {
            Id = "rukia", Name = "Рукия Кuchiki", AnimeName = "Bleach",
            ImageUrl = "char_rukia.jpg", AccentColor = "#818CF8",
            Description = "Ты сочетаешь в себе строгость и теплоту. Правила важны, но для тех, кого любишь, ломаешь их не раздумывая.",
            Traits = new() { "Принципиальный", "Добрый", "Ответственный", "Верный" }
        },
        new Character
        {
            Id = "edward", Name = "Эдвард Элрик", AnimeName = "Fullmetal Alchemist",
            ImageUrl = "char_edward.jpg", AccentColor = "#F59E0B",
            Description = "Ты вспыльчив, но умён и нескончаемо упрям. Несёшь груз ошибок прошлого и идёшь вперёд — исправить то, что сломал.",
            Traits = new() { "Упрямый", "Умный", "Страстный", "Ответственный" }
        },
        new Character
        {
            Id = "asuna", Name = "Асуна Юки", AnimeName = "Sword Art Online",
            ImageUrl = "char_asuna.jpg", AccentColor = "#F472B6",
            Description = "Ты сильный и нежный одновременно. В бою — хладнокровен, в жизни — полон тепла. Ценишь каждый момент, потому что знаешь — он может быть последним.",
            Traits = new() { "Сильный", "Нежный", "Решительный", "Заботливый" }
        },
        new Character
        {
            Id = "hinata", Name = "Хината Хьюга", AnimeName = "Naruto",
            ImageUrl = "char_hinata.jpg", AccentColor = "#A78BFA",
            Description = "Ты тих и скромен, но внутри горит настоящий огонь. Долго терпишь, но в нужный момент находишь в себе силу, которую никто не ожидал.",
            Traits = new() { "Скромный", "Стойкий", "Нежный", "Целеустремлённый" }
        },
        new Character
        {
            Id = "killua", Name = "Килуа Золдик", AnimeName = "Hunter x Hunter",
            ImageUrl = "char_killua.jpg", AccentColor = "#60A5FA",
            Description = "Ты умён, быстр и циничен — но это маска. На самом деле ты глубоко привязан к тем немногим, кому доверяешь.",
            Traits = new() { "Умный", "Циничный", "Преданный", "Быстрый" }
        },
        new Character
        {
            Id = "tohru", Name = "Тохру Хонда", AnimeName = "Fruits Basket",
            ImageUrl = "char_tohru.jpg", AccentColor = "#34D399",
            Description = "Ты — солнце для окружающих. Видишь лучшее в каждом человеке и никогда не сдаёшься на людях. Твоя доброта меняет людей вокруг.",
            Traits = new() { "Добрый", "Оптимист", "Искренний", "Заботливый" }
        },
        new Character
        {
            Id = "l", Name = "Л (Лоулайт)", AnimeName = "Тетрадь смерти",
            ImageUrl = "char_l.jpg", AccentColor = "#E2E8F0",
            Description = "Ты живёшь в мире логики и загадок. Нестандартный, наблюдательный, всегда на несколько шагов впереди. Людей понимаешь лучше, чем кажется.",
            Traits = new() { "Аналитик", "Нестандартный", "Умный", "Загадочный" }
        },
    };

    // ══════════════════════════════════════════════════════
    //  20 ВОПРОСОВ
    // ══════════════════════════════════════════════════════
    public static List<Question> Questions { get; } = new()
    {
        // ─── 1 ───────────────────────────────────────────
        new Question
        {
            Text = "Как ты обычно решаешь трудные проблемы?",
            Answers = new()
            {
                new Answer { Text = "Иду напролом — упорство всегда побеждает",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["tanjiro"]=2,["edward"]=1 } },
                new Answer { Text = "Тщательно анализирую, строю план",
                    Weights = new() { ["light"]=3,["l"]=3,["erwin"]=2,["kakashi"]=1 } },
                new Answer { Text = "Молча делаю то, что нужно",
                    Weights = new() { ["mikasa"]=3,["levi"]=3,["itachi"]=2,["zoro"]=1 } },
                new Answer { Text = "Доверяю интуиции и действую по ситуации",
                    Weights = new() { ["luffy"]=3,["spike"]=2,["zero2"]=2,["power"]=1 } },
            }
        },

        // ─── 2 ───────────────────────────────────────────
        new Question
        {
            Text = "Что для тебя важнее всего в жизни?",
            Answers = new()
            {
                new Answer { Text = "Мечта, к которой иду всю жизнь",
                    Weights = new() { ["naruto"]=3,["zoro"]=3,["luffy"]=2,["edward"]=1 } },
                new Answer { Text = "Справедливость и порядок в мире",
                    Weights = new() { ["light"]=3,["erwin"]=2,["rukia"]=2,["levi"]=1 } },
                new Answer { Text = "Люди, которых я люблю",
                    Weights = new() { ["rem"]=3,["mikasa"]=3,["tanjiro"]=2,["tohru"]=2,["hinata"]=1 } },
                new Answer { Text = "Свобода и жизнь без ограничений",
                    Weights = new() { ["luffy"]=3,["spike"]=3,["zero2"]=2,["gojo"]=1 } },
            }
        },

        // ─── 3 ───────────────────────────────────────────
        new Question
        {
            Text = "Каким ты был(а) в школе?",
            Answers = new()
            {
                new Answer { Text = "Шумным и общительным — все меня знали",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["luffy"]=2,["power"]=1 } },
                new Answer { Text = "Отличником — первый в классе",
                    Weights = new() { ["light"]=3,["l"]=2,["edward"]=2 } },
                new Answer { Text = "Тихим, но надёжным другом",
                    Weights = new() { ["rem"]=3,["hinata"]=3,["tohru"]=2,["mikasa"]=1 } },
                new Answer { Text = "Одиночкой — толпа не мой стиль",
                    Weights = new() { ["levi"]=3,["itachi"]=3,["spike"]=2,["killua"]=2 } },
            }
        },

        // ─── 4 ───────────────────────────────────────────
        new Question
        {
            Text = "Что делаешь, когда кто-то обидел твоего друга?",
            Answers = new()
            {
                new Answer { Text = "Вступлюсь немедленно, один против всех",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["tanjiro"]=2,["edward"]=1 } },
                new Answer { Text = "Нейтрализую угрозу холодно и точно",
                    Weights = new() { ["levi"]=3,["mikasa"]=3,["itachi"]=2,["kakashi"]=1 } },
                new Answer { Text = "Приду на помощь без лишних слов",
                    Weights = new() { ["rem"]=3,["zoro"]=2,["nezuko"]=2,["killua"]=2 } },
                new Answer { Text = "Заставлю пожалеть через хитрость",
                    Weights = new() { ["light"]=3,["l"]=2,["zero2"]=1 } },
            }
        },

        // ─── 5 ───────────────────────────────────────────
        new Question
        {
            Text = "Ты получил(а) невероятную силу. Что делаешь первым?",
            Answers = new()
            {
                new Answer { Text = "Буду тренироваться ещё — предел не достигнут",
                    Weights = new() { ["goku"]=3,["zoro"]=3,["vegeta"]=3,["edward"]=1 } },
                new Answer { Text = "Использую её для справедливости",
                    Weights = new() { ["light"]=3,["erwin"]=2,["rukia"]=2,["mikasa"]=1 } },
                new Answer { Text = "Поставлю на службу тем, кого люблю",
                    Weights = new() { ["rem"]=3,["nezuko"]=3,["zero2"]=2,["tanjiro"]=2 } },
                new Answer { Text = "Покажу всем — я лучший!",
                    Weights = new() { ["gojo"]=3,["vegeta"]=2,["naruto"]=1,["power"]=2 } },
            }
        },

        // ─── 6 ───────────────────────────────────────────
        new Question
        {
            Text = "Как справляешься с серьёзными провалами?",
            Answers = new()
            {
                new Answer { Text = "Сжимаю кулаки и пробую снова",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["tanjiro"]=2,["edward"]=2 } },
                new Answer { Text = "Анализирую ошибку и строю новую стратегию",
                    Weights = new() { ["light"]=3,["l"]=3,["erwin"]=2,["kakashi"]=1 } },
                new Answer { Text = "Молчу, терплю и становлюсь сильнее",
                    Weights = new() { ["zoro"]=3,["mikasa"]=2,["levi"]=2,["itachi"]=2 } },
                new Answer { Text = "Ищу поддержку у близких",
                    Weights = new() { ["rem"]=3,["tohru"]=2,["hinata"]=2,["asuna"]=2 } },
            }
        },

        // ─── 7 ───────────────────────────────────────────
        new Question
        {
            Text = "Что лучше всего описывает твой стиль общения?",
            Answers = new()
            {
                new Answer { Text = "Громко и прямо — зато честно",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["power"]=3,["luffy"]=2 } },
                new Answer { Text = "Вежливо снаружи, но всё просчитываю",
                    Weights = new() { ["light"]=3,["l"]=2,["itachi"]=2,["kakashi"]=1 } },
                new Answer { Text = "Мало слов, но каждое весомо",
                    Weights = new() { ["levi"]=3,["mikasa"]=2,["zoro"]=2,["erwin"]=1 } },
                new Answer { Text = "Открыт и нежен с теми, кому доверяю",
                    Weights = new() { ["rem"]=3,["tohru"]=3,["hinata"]=2,["asuna"]=2 } },
            }
        },

        // ─── 8 ───────────────────────────────────────────
        new Question
        {
            Text = "Твой главный страх?",
            Answers = new()
            {
                new Answer { Text = "Потерять друзей и не защитить их",
                    Weights = new() { ["naruto"]=3,["rem"]=2,["mikasa"]=2,["tanjiro"]=2,["nezuko"]=1 } },
                new Answer { Text = "Оказаться слабее других",
                    Weights = new() { ["goku"]=3,["zoro"]=3,["vegeta"]=3,["levi"]=1 } },
                new Answer { Text = "Что мою цель сочтут неправильной",
                    Weights = new() { ["light"]=3,["erwin"]=2,["itachi"]=2 } },
                new Answer { Text = "Остаться одному, потерять близкого",
                    Weights = new() { ["zero2"]=3,["spike"]=2,["killua"]=2,["asuna"]=2 } },
            }
        },

        // ─── 9 ───────────────────────────────────────────
        new Question
        {
            Text = "Что ты делаешь в редкий свободный день?",
            Answers = new()
            {
                new Answer { Text = "Тренируюсь или соревнуюсь с кем-нибудь",
                    Weights = new() { ["goku"]=3,["zoro"]=3,["vegeta"]=2,["naruto"]=1 } },
                new Answer { Text = "Читаю, строю планы, самосовершенствуюсь",
                    Weights = new() { ["light"]=3,["l"]=3,["edward"]=2,["kakashi"]=1 } },
                new Answer { Text = "Провожу время с дорогими людьми",
                    Weights = new() { ["rem"]=3,["tohru"]=3,["naruto"]=2,["asuna"]=2 } },
                new Answer { Text = "Делаю что хочу — без планов и правил",
                    Weights = new() { ["spike"]=3,["luffy"]=2,["zero2"]=2,["levi"]=1 } },
            }
        },

        // ─── 10 ──────────────────────────────────────────
        new Question
        {
            Text = "Как ты ведёшь себя в команде?",
            Answers = new()
            {
                new Answer { Text = "Беру инициативу, веду за собой",
                    Weights = new() { ["naruto"]=3,["luffy"]=3,["erwin"]=2,["gojo"]=2 } },
                new Answer { Text = "Выполняю роль точно и без лишних слов",
                    Weights = new() { ["mikasa"]=3,["levi"]=3,["zoro"]=2,["kakashi"]=1 } },
                new Answer { Text = "Поддерживаю и слежу чтобы все были в порядке",
                    Weights = new() { ["rem"]=3,["tohru"]=3,["hinata"]=2,["asuna"]=2 } },
                new Answer { Text = "Предпочту работать в одиночку",
                    Weights = new() { ["l"]=3,["spike"]=2,["itachi"]=2,["killua"]=2 } },
            }
        },

        // ─── 11 ──────────────────────────────────────────
        new Question
        {
            Text = "Как ты относишься к правилам?",
            Answers = new()
            {
                new Answer { Text = "Нарушаю если цель оправдывает — правила для слабых",
                    Weights = new() { ["light"]=3,["gojo"]=3,["luffy"]=2,["power"]=2 } },
                new Answer { Text = "Соблюдаю — они держат мир в порядке",
                    Weights = new() { ["rukia"]=3,["erwin"]=2,["levi"]=2,["mikasa"]=1 } },
                new Answer { Text = "Слежу за духом правил, не буквой",
                    Weights = new() { ["kakashi"]=3,["tanjiro"]=2,["edward"]=2,["naruto"]=1 } },
                new Answer { Text = "Правила существуют? Не замечал(а)",
                    Weights = new() { ["luffy"]=3,["goku"]=3,["power"]=2,["naruto"]=1 } },
            }
        },

        // ─── 12 ──────────────────────────────────────────
        new Question
        {
            Text = "Что думаешь о прошлом и ошибках?",
            Answers = new()
            {
                new Answer { Text = "Прошлое не важно — живу настоящим",
                    Weights = new() { ["luffy"]=3,["goku"]=3,["power"]=2,["tanjiro"]=1 } },
                new Answer { Text = "Ошибки нужно исправить — иду вперёд ради этого",
                    Weights = new() { ["edward"]=3,["naruto"]=2,["tanjiro"]=2,["hinata"]=1 } },
                new Answer { Text = "Прошлое — груз, который несу в одиночку",
                    Weights = new() { ["itachi"]=3,["spike"]=3,["levi"]=2,["zero2"]=2 } },
                new Answer { Text = "Анализирую прошлое чтобы не повторять ошибок",
                    Weights = new() { ["l"]=3,["light"]=2,["erwin"]=2,["kakashi"]=2 } },
            }
        },

        // ─── 13 ──────────────────────────────────────────
        new Question
        {
            Text = "Кем тебя считают окружающие?",
            Answers = new()
            {
                new Answer { Text = "Надёжным и добрым — к тебе идут за помощью",
                    Weights = new() { ["tohru"]=3,["tanjiro"]=3,["rem"]=2,["hinata"]=2 } },
                new Answer { Text = "Крутым — немного боятся, но уважают",
                    Weights = new() { ["levi"]=3,["gojo"]=3,["itachi"]=2,["vegeta"]=2 } },
                new Answer { Text = "Непредсказуемым — никогда не знают чего ждать",
                    Weights = new() { ["zero2"]=3,["power"]=3,["luffy"]=2,["spike"]=1 } },
                new Answer { Text = "Умным — сначала думает, потом говорит",
                    Weights = new() { ["light"]=3,["l"]=3,["kakashi"]=2,["edward"]=1 } },
            }
        },

        // ─── 14 ──────────────────────────────────────────
        new Question
        {
            Text = "Какова твоя реакция на сильного врага?",
            Answers = new()
            {
                new Answer { Text = "Азарт! Наконец-то достойный соперник",
                    Weights = new() { ["goku"]=3,["vegeta"]=3,["naruto"]=2,["zoro"]=2 } },
                new Answer { Text = "Оцениваю угрозу, строю тактику",
                    Weights = new() { ["levi"]=3,["erwin"]=3,["l"]=2,["kakashi"]=2 } },
                new Answer { Text = "Страх есть, но буду защищать своих",
                    Weights = new() { ["tanjiro"]=3,["mikasa"]=2,["rem"]=2,["nezuko"]=2 } },
                new Answer { Text = "Холодно принимаю бой — эмоций нет",
                    Weights = new() { ["itachi"]=3,["spike"]=3,["killua"]=2,["levi"]=1 } },
            }
        },

        // ─── 15 ──────────────────────────────────────────
        new Question
        {
            Text = "Что заставляет тебя двигаться вперёд?",
            Answers = new()
            {
                new Answer { Text = "Мечта — стать лучшим / достичь вершины",
                    Weights = new() { ["naruto"]=3,["goku"]=2,["zoro"]=3,["vegeta"]=2 } },
                new Answer { Text = "Желание изменить мир к лучшему",
                    Weights = new() { ["light"]=3,["erwin"]=3,["tanjiro"]=2,["edward"]=1 } },
                new Answer { Text = "Любовь к конкретному человеку",
                    Weights = new() { ["rem"]=3,["mikasa"]=3,["zero2"]=2,["asuna"]=2 } },
                new Answer { Text = "Просто живу — не задумываюсь",
                    Weights = new() { ["luffy"]=3,["goku"]=2,["power"]=2,["spike"]=1 } },
            }
        },

        // ─── 16 ──────────────────────────────────────────
        new Question
        {
            Text = "Как ты переживаешь серьёзную утрату или конец важной главы в жизни?",
            Answers = new()
            {
                new Answer { Text = "Стараюсь не зацикливаться — живу настоящим днём",
                    Weights = new() { ["luffy"]=3,["goku"]=3,["power"]=2,["naruto"]=1 } },
                new Answer { Text = "Если ради дела нужно отдать всё — сделаю, что должен(а)",
                    Weights = new() { ["itachi"]=3,["erwin"]=3,["levi"]=2,["tanjiro"]=2 } },
                new Answer { Text = "Так быть не должно — буду сопротивляться и искать выход",
                    Weights = new() { ["edward"]=3,["naruto"]=2,["tanjiro"]=2,["mikasa"]=1 } },
                new Answer { Text = "Это часть пути — переживу и пойду дальше, без паники",
                    Weights = new() { ["spike"]=3,["kakashi"]=3,["zoro"]=2,["l"]=1 } },
            }
        },

        // ─── 17 ──────────────────────────────────────────
        new Question
        {
            Text = "Как ты относишься к своей уникальности?",
            Answers = new()
            {
                new Answer { Text = "Горжусь — быть лучшим моя цель",
                    Weights = new() { ["gojo"]=3,["vegeta"]=3,["light"]=2,["goku"]=1 } },
                new Answer { Text = "Стараюсь не выделяться — важнее результат",
                    Weights = new() { ["levi"]=3,["itachi"]=2,["kakashi"]=2,["mikasa"]=1 } },
                new Answer { Text = "Немного стесняюсь — лишь бы не быть обузой",
                    Weights = new() { ["hinata"]=3,["rem"]=2,["tohru"]=2,["nezuko"]=2 } },
                new Answer { Text = "Мне всё равно — я просто я",
                    Weights = new() { ["luffy"]=3,["spike"]=3,["zero2"]=2,["power"]=2 } },
            }
        },

        // ─── 18 ──────────────────────────────────────────
        new Question
        {
            Text = "Выбери способ провести вечер:",
            Answers = new()
            {
                new Answer { Text = "Тренировка до изнеможения",
                    Weights = new() { ["goku"]=3,["zoro"]=3,["vegeta"]=2,["tanjiro"]=1 } },
                new Answer { Text = "Решаю сложную задачу / изучаю что-то новое",
                    Weights = new() { ["l"]=3,["light"]=2,["edward"]=3,["kakashi"]=1 } },
                new Answer { Text = "Уютный вечер с близкими людьми",
                    Weights = new() { ["rem"]=3,["tohru"]=3,["asuna"]=2,["tanjiro"]=2 } },
                new Answer { Text = "Смотрю в потолок и ни о чём не думаю",
                    Weights = new() { ["spike"]=3,["levi"]=2,["kakashi"]=2,["luffy"]=1 } },
            }
        },

        // ─── 19 ──────────────────────────────────────────
        new Question
        {
            Text = "Что скажешь о доверии людям?",
            Answers = new()
            {
                new Answer { Text = "Доверяю всем — люди в основе своей хорошие",
                    Weights = new() { ["tohru"]=3,["naruto"]=3,["tanjiro"]=2,["luffy"]=2 } },
                new Answer { Text = "Доверяю только проверенным — и то осторожно",
                    Weights = new() { ["levi"]=3,["killua"]=3,["spike"]=2,["itachi"]=2 } },
                new Answer { Text = "Доверяю тем, кто это заслужил делами",
                    Weights = new() { ["erwin"]=3,["zoro"]=2,["mikasa"]=2,["kakashi"]=2 } },
                new Answer { Text = "Людей трудно понять — предпочитаю наблюдать",
                    Weights = new() { ["l"]=3,["light"]=2,["zero2"]=2,["hinata"]=1 } },
            }
        },

        // ─── 20 ──────────────────────────────────────────
        new Question
        {
            Text = "Выбери девиз, который ближе всего к тебе:",
            Answers = new()
            {
                new Answer { Text = "«Я никогда не сдаюсь — это мой путь!»",
                    Weights = new() { ["naruto"]=4,["tanjiro"]=3,["edward"]=2,["goku"]=1 } },
                new Answer { Text = "«Цель оправдывает средства»",
                    Weights = new() { ["light"]=4,["erwin"]=3,["itachi"]=2 } },
                new Answer { Text = "«Жить свободно — единственный правильный выбор»",
                    Weights = new() { ["luffy"]=4,["spike"]=3,["zero2"]=2,["power"]=2 } },
                new Answer { Text = "«Молча делай. Слова лишние»",
                    Weights = new() { ["levi"]=4,["zoro"]=3,["mikasa"]=2,["kakashi"]=2 } },
            }
        },
    };
}
