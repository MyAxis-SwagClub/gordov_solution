<Page x:Class="CanteenApp.Pages.BuildTrayPage"
      xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
      xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
      Background="{StaticResource LightBgBrush}"
      Title="Составить поднос">

    <Grid Margin="24">
        <Grid.RowDefinitions>
            <RowDefinition Height="Auto"/>
            <RowDefinition Height="*"/>
            <RowDefinition Height="Auto"/>
        </Grid.RowDefinitions>

        <TextBlock Grid.Row="0" Text="Составьте свой поднос"
                   FontSize="20" FontWeight="Bold"
                   Foreground="{StaticResource TextBrush}" Margin="0,0,0,16"/>

        <!-- ─── Прокручиваемая область выбора блюд ──────────────────────── -->
        <ScrollViewer Grid.Row="1" VerticalScrollBarVisibility="Auto">
            <StackPanel>

                <!-- Суп -->
                <TextBlock Text="🍲  Суп (необязательно)"
                           FontSize="16" FontWeight="SemiBold"
                           Foreground="{StaticResource PrimaryBrush}" Margin="0,0,0,6"/>
                <ComboBox x:Name="CmbSoup" Height="36" Margin="0,0,0,16"
                          DisplayMemberPath="Name"
                          SelectedValuePath="Id"/>

                <!-- Второе -->
                <TextBlock Text="🍽  Второе (необязательно)"
                           FontSize="16" FontWeight="SemiBold"
                           Foreground="{StaticResource PrimaryBrush}" Margin="0,0,0,6"/>
                <ComboBox x:Name="CmbMain" Height="36" Margin="0,0,0,16"
                          DisplayMemberPath="Name"
                          SelectedValuePath="Id"/>

                <!-- Салат -->
                <TextBlock Text="🥗  Салат (необязательно)"
                           FontSize="16" FontWeight="SemiBold"
                           Foreground="{StaticResource PrimaryBrush}" Margin="0,0,0,6"/>
                <ComboBox x:Name="CmbSalad" Height="36" Margin="0,0,0,16"
                          DisplayMemberPath="Name"
                          SelectedValuePath="Id"/>

                <!-- Питьё -->
                <TextBlock Text="🥤  Питьё (необязательно)"
                           FontSize="16" FontWeight="SemiBold"
                           Foreground="{StaticResource PrimaryBrush}" Margin="0,0,0,6"/>
                <ComboBox x:Name="CmbDrink" Height="36" Margin="0,0,0,24"
                          DisplayMemberPath="Name"
                          SelectedValuePath="Id"/>

                <!-- Итого -->
                <Border Background="White" CornerRadius="8" Padding="16"
                        BorderBrush="{StaticResource AccentBrush}" BorderThickness="2">
                    <StackPanel>
                        <TextBlock Text="Итого:" FontSize="15"
                                   Foreground="{StaticResource SubTextBrush}"/>
                        <TextBlock x:Name="TxtTotal" FontSize="22" FontWeight="Bold"
                                   Foreground="{StaticResource PrimaryBrush}"
                                   Text="0,00 ₽"/>
                    </StackPanel>
                </Border>

            </StackPanel>
        </ScrollViewer>

        <!-- ─── Кнопка "Оформить" ────────────────────────────────────────── -->
        <Button Grid.Row="2" Content="Выбрать место и оплатить →"
                Style="{StaticResource GreenButton}"
                FontSize="15" Margin="0,16,0,0"
                HorizontalAlignment="Center"
                Click="BtnCheckout_Click"/>
    </Grid>
</Page>
