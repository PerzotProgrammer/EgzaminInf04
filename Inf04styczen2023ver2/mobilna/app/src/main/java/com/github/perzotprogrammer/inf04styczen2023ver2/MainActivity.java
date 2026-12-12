package com.github.perzotprogrammer.inf04styczen2023ver2;

import android.os.Bundle;
import android.widget.ArrayAdapter;
import android.widget.EditText;
import android.widget.ListView;

import androidx.appcompat.app.AppCompatActivity;
import androidx.core.graphics.Insets;
import androidx.core.view.ViewCompat;
import androidx.core.view.WindowCompat;
import androidx.core.view.WindowInsetsCompat;

import java.util.ArrayList;
import java.util.List;

public class MainActivity extends AppCompatActivity {

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);
        WindowCompat.enableEdgeToEdge(getWindow());
        setContentView(R.layout.activity_main);
        ViewCompat.setOnApplyWindowInsetsListener(findViewById(R.id.main), (v, insets) -> {
            Insets systemBars = insets.getInsets(WindowInsetsCompat.Type.systemBars());
            v.setPadding(systemBars.left, systemBars.top, systemBars.right, systemBars.bottom);
            return insets;
        });


        List<String> list = new ArrayList<>();

        list.add("Zakupy: chleb, masło, ser");
        list.add("Do zrobienia: obiad, umyć podłogi");
        list.add("weekend: kino, spacer z psem");

        ListView listView = findViewById(R.id.lv_lista);

        ArrayAdapter<String> arrayAdapter =
                new ArrayAdapter<>(this, R.layout.lista_element, R.id.tv_lista_element, list);
        listView.setAdapter(arrayAdapter);

        EditText editText = findViewById(R.id.et_element);

        findViewById(R.id.btn_dodaj).setOnClickListener(l -> {
            arrayAdapter.add(editText.getText().toString());
            arrayAdapter.notifyDataSetChanged();
        });
    }
}