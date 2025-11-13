# MonsterCouchTask

Udało mi się zrobić wszystkie rzeczy z instrukcji poza obsługą nawigowania klawiaturą po menu, bo nie starczyło mi już czasu.
Najważniejsza rzecz, którą dodatkowo wypadałoby obsłużyć to Gameplay Area dla różnych rozdzielczości. Aktualnie gra działa dla 16:9 Aspect i obowiązkowo należałoby obsłużyć prawidłowe skalowanie Gameplay Canvasu dla różnych rozdzielczości.
Dodatkowo obsłużyłem zachowanie przeciwników i nadałem im losowe prędkości z przedziału.
Żeby zachować porządek z referencjami rozważyłbym użycie Zenjecta w projekcie. Mógłby to być Kontener, który przechodzi między scenami i miałby najważniejsze referencje, które można by było injectować. Rozwiązanie obecnie korzysta tylko z jednej sceny dla oszczędności czasu, ale można jak najbardziej zaimplementować nawigowanie z użyciem wielu scen. Wtedy Kontener musiałby mieć zachowanie Don't Destroy On Load.
Oczywiście można dodać animacje UI lub w Gameplayu korzystając z pluginu DOTween.
Warto również pochylić się nad optymalizacją i skorzystać z Object Poolingu. W obecnym rozwiązaniu instancjonujemy 1000 przeciwników i gdy inicjalizowanie ich byłoby bardziej złożone to napewno trzeba się zastanowić w jaki sposób instancjonować przeciwników i kiedy.
Jeśli instancjonowanie będzie złożone to powinniśmy to zrobić wcześniej, żeby na przycisk wejścia do gry, gracz nie odczuł braku responsywności przez zbyt duży narzut na CPU w celu zainstancjonowania i inicjalizacji 1000 przeciwników.

W pierwszej kolejności obowiązkowo należy obsłużyć Gameplay pod różne rozdzielczości na co nie starczyło mi już po prostu czasu.
Używając Zenjecta w projekcie dodatkowo moglibyśmy bardziej poukładać logikę gry i korzystać z eventów i pisać zgodnie z programowaniem polegającym na akcjach. Dodatkowo mielibyśmy większą kontrolę nad zachowaniem dobrych zasad programowania jak na przykład Dependency Inversion Principle, dodatkowo nie musielibyśmy robić żadnych Singletonów.
