<Window x:Class="CanteenApp.MainWindow"
        xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
        xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
        Title="Столовая" Height="700" Width="1000"
        WindowStartupLocation="CenterScreen"
        Background="{StaticResource LightBgBrush}">

    <Grid>
        <Grid.RowDefinitions>
            <RowDefinition Height="56"/>   <!-- шапка -->
            <RowDefinition Height="*"/>    <!-- контент -->
        </Grid.RowDefinitions>

        <!-- ─── Шапка ─────────────────────────────────────────── -->
        <Border Grid.Row="0" Background="{StaticResource PrimaryBrush}">
            <Grid Margin="16,0">
                <TextBlock Text="🍽 Столовая"
                           Foreground="White" FontSize="22" FontWeight="Bold"
                           VerticalAlignment="Center"/>
                <!-- Кнопка "На главную" — видна только не на главной странице -->
                <Button x:Name="BtnHome" Content="← Главная"
                        HorizontalAlignment="Right"
                        Style="{StaticResource GreenButton}"
                        Background="#1B5E20"
                        Click="BtnHome_Click" Visibility="Collapsed"/>
            </Grid>
        </Border>

        <!-- ─── Фрейм для страниц ─────────────────────────────── -->
        <!-- NavigationUI скрываем — управляем навигацией сами -->
        <Frame x:Name="MainFrame" Grid.Row="1"
               NavigationUIVisibility="Hidden"/>
    </Grid>
</Window>
